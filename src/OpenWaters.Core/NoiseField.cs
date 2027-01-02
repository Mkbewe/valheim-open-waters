using System;

namespace OpenWaters
{
    internal interface INoise
    {
        float Perlin(double x, double y);
    }

    internal sealed class NoiseFieldConfig
    {
        public float FrequencyScale = 1f;
        public float LandFraction = 1f;
        public float DetailDamping = 1f;
        public float Offset0;
        public float Offset1;
        public float MinMountainDistance = 1000f;
        public float NoisePower = 1f;
        public float IslandMaskStrength;
        public float IslandMaskScale = 1f;
        public bool SmallStartIsland;
        public float SmallStartScale = 1f;
        public float SmallStartSizeScale = 1f;
        // Seed-derived structure bias. 0.5 is neutral (the old behaviour).
        public float SmallStartShape = 0.5f;
        // Independent seed-derived silhouette bias: elongation/orientation,
        // core strength and land warp. Shape drives the land pattern; variant
        // drives the footprint, so worlds do not all share one round blueprint.
        public float SmallStartVariant = 0.5f;

        public NoiseFieldConfig Clone()
        {
            return (NoiseFieldConfig)MemberwiseClone();
        }
    }

    internal static class MathUtil
    {
        public const float TwoPi = 6.28318530718f;

        public static float Clamp01(float value)
        {
            return value < 0f ? 0f : value > 1f ? 1f : value;
        }

        public static float Lerp(float from, float to, float t)
        {
            return from + (to - from) * Clamp01(t);
        }

        public static float LerpStep(float from, float to, float value)
        {
            return Clamp01((value - from) / (to - from));
        }

        public static float SmoothStep(float from, float to, float value)
        {
            float t = Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        public static float Sqrt(float value)
        {
            return (float)Math.Sqrt(value);
        }
    }

    internal sealed class NoiseField
    {
        private const float OceanEdgeStart = 10000f;
        private const float OceanEdgeEnd = 10500f;
        private const float OceanEdgeInner = 10490f;
        private const float StartFadeInner = 400f;
        private const float StartFadeOuter = 1000f;
        private const float MaskFrequency = 0.00035f;
        private const float MountainProtectStart = 0.28f;
        private const float MountainProtectSpan = 0.1f;
        private const float MountainProtectCap = 0.38f;
        private const float HeightRestoreStart = 0.40f;
        private const float HeightRestoreEnd = 0.65f;
        private const float SmallIslandOuterRadius = 1000f;
        // 1.6x the island radius: the original terrain is held back out to here,
        // so the spawn island sits in a wide ring of open water.
        private const float SmallIslandClearanceRadius = 1600f;
        // 0.01 of base height is roughly 2 m (height in metres / 200).
        private const float SmallIslandFloor = 0.27f;
        // Base height (before the -0.07 offset) of the 30 m waterline.
        private const float SmallIslandWaterline = 0.22f;
        // One continuous height field, like vanilla: a shallow, rippled seabed
        // with a real depth gradient (the map draws its wave contours from it),
        // then a wide ramp through the waterline up to the land ceiling.
        private const float SmallIslandShallowWater = 0.10f;
        private const float SmallIslandWaterSlope = 0.05f;
        private const float SmallIslandWaterRipple = 0.03f;
        // Halve the underwater drop: without this the shore has to climb the
        // whole seabed-to-ceiling span at once and becomes a vertical wall.
        private const float SmallIslandBeachSlopeFactor = 0.5f;
        // The shallow, rippled shelf that draws the minimap's wave contours
        // belongs to the coast only. Beyond this band the seabed is deep and
        // flat, so waves stop well before the shaped area ends. Fractions of
        // the clearance radius, so they scale with the island.
        private const float SmallIslandCoastalStart = 0.70f;
        private const float SmallIslandCoastalEnd = 0.94f;
        private const float SmallIslandFadeWidth = 250f;
        private const float SmallIslandCoreRadius = 200f;
        // Wide, land-biased ramp: its midpoint sits below the noise mean so a
        // solid island forms, while the linear slope stays gentle (~17%).
        private const float SmallIslandPatternLow = 0.10f;
        private const float SmallIslandPatternHigh = 0.70f;
        // Narrower ramp = the occasional steep cliff.
        private const float SmallIslandCliffPatternLow = 0.24f;
        private const float SmallIslandCliffPatternHigh = 0.52f;
        // Most shores are beaches; only the rare high-noise spots become cliffs.
        internal const float SmallIslandCliffChance = 0.90f;
        // Land height texture only (applied well above the waterline). These
        // octaves must never decide where land is: crossing the waterline at
        // 67 m / 22 m scales scatters tiny islets everywhere.
        private const float SmallIslandCoastDetail = 0.05f;
        private const float SmallIslandCoastFine = 0.02f;
        // Mid-frequency domain warp: bends the land-mask sampling coordinates
        // and the radial edge so the shoreline is not a ruler-straight level
        // set. It moves where the smooth field is sampled, not its height, so
        // the coast stays one curve and cannot scatter islets.
        private const float SmallIslandCoastWarpFrequency = 0.010f;
        private const float SmallIslandCoastWarpAmplitude = 35f;
        private const float SmallIslandEdgeWarp = 180f;
        private const float SmallIslandShapeRotation = 2.4f;
        private const float SmallIslandShapeSpread = 0.12f;
        // Vanilla's Meadows Perlin relief can lift the shallow coastal water
        // above the surface and scatter tiny islets. Keep this fraction of it
        // in water (enough for the map's wave contours), all of it on land.
        public const float SmallIslandCoastalReliefFactor = 0.2f;

        private readonly INoise _noise;
        private readonly NoiseFieldConfig _config;

        public NoiseField(INoise noise, NoiseFieldConfig config)
        {
            _noise = noise;
            _config = config;
        }

        public float LandFraction => _config.LandFraction;
        public float FrequencyScale => _config.FrequencyScale;
        public float DetailDamping => _config.DetailDamping;
        public float SmallStartRadius => SmallIslandOuterRadius * _config.SmallStartScale;
        public float SmallStartClearanceRadius => SmallIslandClearanceRadius * _config.SmallStartScale;
        public float SmallStartBiomeRadius => SmallStartRadius + SmallIslandFadeWidth;

        // The vanilla river-band carve can cut a deep channel through the
        // shallow coastal water and turn it back into Ocean. Keep it off the
        // whole cleared zone, and let it fade in where the open ocean starts.
        // Streams themselves are thinned at the source.
        public float SmallStartRiverWeight(float wx, float wy)
        {
            if (!_config.SmallStartIsland)
            {
                return 1f;
            }
            float distance = MathUtil.Sqrt(wx * wx + wy * wy);
            return MathUtil.SmoothStep(
                SmallStartClearanceRadius,
                SmallStartClearanceRadius + SmallIslandFadeWidth,
                distance);
        }

        // The whole area the mod reshapes for the small start island (the
        // island, its islets and the coastal water) is Meadows. A distance
        // check avoids biome leaks where island analysis missed a separate
        // islet and left a vanilla Black Forest patch behind. The biome ends
        // where the height blend ends; ending it at the inner radius left a
        // perfectly round colour edge on the minimap.
        public bool IsSmallStartShapedArea(float wx, float wy)
        {
            if (!_config.SmallStartIsland)
            {
                return false;
            }
            float radius = SmallStartClearanceRadius + SmallIslandFadeWidth;
            return wx * wx + wy * wy <= radius * radius;
        }

        // 1 near the island, 0 at the end of the height blend. Every height
        // modification fades with this weight, so the shaped area joins the
        // vanilla terrain continuously instead of at a hard circle.
        public float SmallStartShapeWeight(float wx, float wy)
        {
            if (!_config.SmallStartIsland)
            {
                return 0f;
            }
            float distance = MathUtil.Sqrt(wx * wx + wy * wy);
            float radius = SmallStartClearanceRadius;
            return 1f - MathUtil.SmoothStep(
                radius - SmallIslandFadeWidth,
                radius + SmallIslandFadeWidth,
                distance);
        }

        // 1 over the shallow coastal shelf, 0 in the deep open water. The
        // minimap draws wave contours from height changes, so the deep part
        // is flat and draws none.
        public float SmallStartCoastalWeight(float wx, float wy)
        {
            if (!_config.SmallStartIsland)
            {
                return 0f;
            }
            float distance = MathUtil.Sqrt(wx * wx + wy * wy);
            float radius = SmallStartClearanceRadius;
            return 1f - MathUtil.SmoothStep(
                radius * SmallIslandCoastalStart,
                radius * SmallIslandCoastalEnd,
                distance);
        }

        public string LandReductionDescription => LandReduction.Describe(_config);

        public float Fade(float wx, float wy)
        {
            return MathUtil.SmoothStep(
                StartFadeInner, StartFadeOuter, MathUtil.Sqrt(wx * wx + wy * wy));
        }

        public static float ShapeHeight(float value, float power, float fade)
        {
            float shaped = value > 1f
                ? value
                : (float)Math.Pow(Math.Max(value, 0f), power);
            // Fade the reduction out above the mountain band so ranges stay wide
            // and slopes keep the vanilla shape. The land threshold is below
            // HeightRestoreStart, so the fade itself does not change the land
            // fraction; the power transform still lowers low land.
            shaped = MathUtil.Lerp(
                shaped, value,
                MathUtil.SmoothStep(HeightRestoreStart, HeightRestoreEnd, value));
            return MathUtil.Lerp(value, shaped, fade);
        }

        public static float ShapeSmallCluster(
            float original, float synthetic, float distance, float radius)
        {
            float blend = 1f - MathUtil.SmoothStep(
                radius - SmallIslandFadeWidth, radius + SmallIslandFadeWidth, distance);
            return MathUtil.Lerp(original, synthetic, blend);
        }

        public static float SmallIslandShape(float broad, float detail)
        {
            float shape = MathUtil.SmoothStep(0.18f, 0.78f, broad);
            return shape * 0.88f + detail * 0.12f;
        }

        // Halve the underwater drop towards the waterline. Land is untouched,
        // so the ceiling and the island outline stay put; the shore just climbs
        // half as steeply out of the water.
        public static float SmallIslandBeachSlope(float height)
        {
            if (height >= SmallIslandWaterline)
            {
                return height;
            }
            return SmallIslandWaterline -
                (SmallIslandWaterline - height) * SmallIslandBeachSlopeFactor;
        }

        // Damp vanilla's Meadows relief in shallow coastal water (so relief
        // bumps cannot lift it into tiny islets), then let it return gradually
        // across the beach. A hard water/land threshold here made the final
        // height jump by several metres within one terrain sample: a vertical
        // cliff all along the coast. Both arguments are in METRES, because
        // GetBiomeHeight returns metres; the waterline is 30 m.
        public static float SmallIslandCoastalRelief(float baseHeight, float height)
        {
            float waterline = LandCalibrator.VisibleLandThreshold * 200f;
            float weight = SmallIslandCoastalReliefFactor +
                (1f - SmallIslandCoastalReliefFactor) *
                MathUtil.SmoothStep(waterline, waterline + 14f, baseHeight);
            return baseHeight + (height - baseHeight) * weight;
        }

        // Lowlands: compress the height above the waterline so most of the
        // island sits just above the sea, with only the rare high spots
        // reaching the ceiling. The waterline and the ceiling stay put, so
        // the island's outline and maximum height do not change.
        public static float SmallIslandLowland(float height)
        {
            if (height <= SmallIslandWaterline)
            {
                return height;
            }
            float span = SmallIslandFloor - SmallIslandWaterline;
            float t = MathUtil.Clamp01((height - SmallIslandWaterline) / span);
            // t*t keeps a gentle rise; t*t*t would flatten the island further.
            return SmallIslandWaterline + span * t * t;
        }

        public float BaseHeight(float wx, float wy)
        {
            float frequency = _config.FrequencyScale;
            float distance = MathUtil.Sqrt(wx * wx + wy * wy);
            double nx = wx + 100000.0 + _config.Offset0;
            double ny = wy + 100000.0 + _config.Offset1;

            float value = 0f;
            value += _noise.Perlin(nx * 0.002 * 0.5 * frequency, ny * 0.002 * 0.5 * frequency)
                * _noise.Perlin(nx * 0.003 * 0.5 * frequency, ny * 0.003 * 0.5 * frequency);
            value += _noise.Perlin(nx * 0.002 * frequency, ny * 0.002 * frequency)
                * _noise.Perlin(nx * 0.003 * frequency, ny * 0.003 * frequency)
                * value * 0.9f;
            value += _noise.Perlin(nx * 0.005 * frequency, ny * 0.005 * frequency)
                * _noise.Perlin(nx * 0.01 * frequency, ny * 0.01 * frequency)
                * 0.5f * _config.DetailDamping * value;

            float fade = Fade(wx, wy);
            if (_config.IslandMaskStrength > 0f)
            {
                // Slow mask modulates land density around 1: large continents in
                // high areas, small islets and archipelagos in low areas. It never
                // changes the heightfield directly and fades out near spawn.
                // Mirroring Y keeps the north and south halves equally land-rich.
                double mx = nx * MaskFrequency * _config.IslandMaskScale;
                double my = Math.Abs(wy) * MaskFrequency * _config.IslandMaskScale;
                float mask = 0.7f * _noise.Perlin(mx, my) +
                    0.3f * _noise.Perlin(mx * 2.1 + 7.3, my * 2.1 - 4.1);
                float factor = 1f + _config.IslandMaskStrength * (mask - 0.5f) * 2f;
                value *= MathUtil.Lerp(1f, factor, fade);
            }

            if (_config.NoisePower > 1f)
            {
                value = ShapeHeight(value, _config.NoisePower, fade);
            }

            if (_config.SmallStartIsland)
            {
                float islandRadius = SmallStartRadius;
                float clearanceRadius = SmallStartClearanceRadius;
                if (distance < clearanceRadius + SmallIslandFadeWidth)
                {
                    // Shape drives the land pattern; variant drives the
                    // footprint (elongation, orientation, core strength, warp).
                    // 0.5 is the neutral value for both.
                    float shape = _config.SmallStartShape;
                    float angle = (shape - 0.5f) * SmallIslandShapeRotation;
                    float cosA = (float)Math.Cos(angle);
                    float sinA = (float)Math.Sin(angle);
                    double sx = (double)wx * cosA - (double)wy * sinA +
                        100000.0 + _config.Offset0;
                    double sy = (double)wx * sinA + (double)wy * cosA +
                        100000.0 + _config.Offset1;

                    // The footprint must not be one circle for every seed.
                    // Shape drives the land pattern; variant drives the
                    // silhouette: elongation, orientation, core strength and
                    // the low-frequency warp of the coastline.
                    float variant = _config.SmallStartVariant;
                    float bearing = (float)Math.Atan2(wy, wx);
                    float elongation = 0.06f + variant * 0.18f;
                    float lobe = 0.03f + shape * 0.04f;
                    float orientation = variant * MathUtil.TwoPi;
                    float footprint = 1f +
                        elongation * (float)Math.Cos(2.0 * (bearing - orientation)) +
                        lobe * (float)Math.Cos(
                            3.0 * (bearing - orientation) + shape * MathUtil.TwoPi);
                    float outerRadius = islandRadius * footprint;
                    float maxOuter = islandRadius * (1f + elongation + lobe);
                    float coreStrength = 0.40f + (1f - variant) * 0.60f;
                    float warpAmplitude = 100f + variant * 150f;

                    // Vanilla builds ONE continuous height field: deep water
                    // far from land, a gentle slope through the waterline, low
                    // land above it. A flat shelf squeezed onto the waterline
                    // lets every relief bump become an islet, and a hard max()
                    // between shelf and land makes a steep bank. Mimic vanilla:
                    // one ramp from a seabed that deepens outward to the ceiling.
                    float ripple = _noise.Perlin(
                        sx * 0.0018 + 17.1, sy * 0.0018 - 9.4);
                    float outward = MathUtil.SmoothStep(
                        islandRadius * 0.5f, clearanceRadius, distance);
                    // Clamp only the floor so the water never becomes Ocean
                    // biome. The minimap draws its wave contours from these
                    // height changes, so they belong to the coast only.
                    float shelf = SmallIslandShallowWater +
                        SmallIslandWaterSlope * (1f - outward) +
                        (ripple - 0.5f) * SmallIslandWaterRipple;
                    float waterFloor = Math.Max(SmallIslandShallowWater, shelf);
                    // Beyond the coastal band the seabed is deep and flat: no
                    // gradient, no ripple, no wave contours, and no visible
                    // circular edge where the shaped water ends.
                    float coastalWeight = SmallStartCoastalWeight(wx, wy);
                    float synthetic = MathUtil.Lerp(
                        SmallIslandShallowWater, waterFloor, coastalWeight);
                    if (distance < maxOuter)
                    {
                        // Replace the original height field near the centre with
                        // our own field. The land/water mask uses only low
                        // frequencies; fine noise is kept as height texture on
                        // land so it cannot break the coast into tiny islets.
                        // A slow warp bends bays and promontories without
                        // introducing the high-frequency islets the old fix
                        // removed.
                        float warpX = (_noise.Perlin(
                            sx * 0.0022 - 11.7, sy * 0.0022 + 5.2) - 0.5f) * warpAmplitude;
                        float warpY = (_noise.Perlin(
                            sx * 0.0022 + 19.4, sy * 0.0022 - 8.1) - 0.5f) * warpAmplitude;
                        // A second, finer warp bends the coastline itself.
                        // Warping coordinates (not height) keeps a single
                        // connected contour, so no tiny islets appear.
                        float coastWarpX = (_noise.Perlin(
                            sx * SmallIslandCoastWarpFrequency + 73.1,
                            sy * SmallIslandCoastWarpFrequency - 28.6) - 0.5f) *
                            SmallIslandCoastWarpAmplitude;
                        float coastWarpY = (_noise.Perlin(
                            sx * SmallIslandCoastWarpFrequency - 51.9,
                            sy * SmallIslandCoastWarpFrequency + 64.2) - 0.5f) *
                            SmallIslandCoastWarpAmplitude;
                        float coastWarpDistance = (_noise.Perlin(
                            sx * SmallIslandCoastWarpFrequency + 13.3,
                            sy * SmallIslandCoastWarpFrequency - 47.8) - 0.5f) *
                            SmallIslandCoastWarpAmplitude;
                        double bx = sx + warpX + coastWarpX;
                        double by = sy + warpY + coastWarpY;
                        float broad = _noise.Perlin(
                            bx * 0.004 + 7.7, by * 0.004 - 3.1);
                        float detail = _noise.Perlin(
                            bx * 0.009 - 2.3, by * 0.009 + 9.1);
                        float coast = _noise.Perlin(
                            sx * 0.015 + 31.7, sy * 0.015 - 6.4);
                        float fine = _noise.Perlin(
                            sx * 0.045 - 14.2, sy * 0.045 + 3.8);
                        float edgeWarp = _noise.Perlin(
                            sx * 0.0032 - 27.3, sy * 0.0032 + 8.6);
                        float cliffNoise = _noise.Perlin(
                            sx * 0.02 + 41.3, sy * 0.02 - 17.9);
                        bool cliff = cliffNoise > SmallIslandCliffChance;
                        // Coastline from low-frequency noise only (vanilla uses
                        // 0.001-0.01/m). Its level set is a clean contour, not
                        // a scatter of tiny islets.
                        float coastField = MathUtil.Clamp01(
                            SmallIslandShape(broad, detail));
                        float islandScale = Math.Max(
                            0.5f, Math.Min(2f, _config.SmallStartSizeScale));
                        float shift = (islandScale - 1f) * 0.10f +
                            (shape - 0.5f) * SmallIslandShapeSpread;
                        float low = Math.Max(0.05f, Math.Min(0.95f,
                            (cliff ? SmallIslandCliffPatternLow
                                : SmallIslandPatternLow) - shift));
                        float high = Math.Max(low + 0.05f, Math.Min(0.98f,
                            (cliff ? SmallIslandCliffPatternHigh
                                : SmallIslandPatternHigh) - shift));
                        float land = MathUtil.LerpStep(low, high, coastField);
                        float coreRadius = SmallIslandCoreRadius *
                            _config.SmallStartScale * islandScale *
                            (0.7f + shape * 0.6f);
                        float core = coreStrength *
                            (1f - MathUtil.SmoothStep(0f, coreRadius, distance));
                        float warpedDistance = distance +
                            (edgeWarp - 0.5f) * SmallIslandEdgeWarp *
                            (0.7f + shape * 0.6f) + coastWarpDistance;
                        // The footprint itself is the seed-derived angular
                        // radius. A second circular cap would cut every
                        // elongated or lobed silhouette back into a disc.
                        float radial = 1f - MathUtil.SmoothStep(
                            outerRadius * (0.45f + shape * 0.2f),
                            outerRadius, warpedDistance);
                        // 0 = open water, 1 = solid land. One smooth signal.
                        float landAmount = Math.Max(core, land) * radial;
                        // Single continuous ramp from seabed to ceiling. The
                        // waterline is crossed once, gently: no hard max()
                        // crease, no compression of the whole field onto it.
                        synthetic = MathUtil.Lerp(
                            waterFloor, SmallIslandFloor, landAmount);
                        // Fine noise is only height texture on established
                        // land: it must never decide land vs water.
                        float fineGate = MathUtil.SmoothStep(
                            SmallIslandWaterline + 0.005f,
                            SmallIslandWaterline + 0.02f, synthetic);
                        float texture = ((coast - 0.5f) * SmallIslandCoastDetail +
                            (fine - 0.5f) * SmallIslandCoastFine) * fineGate;
                        // Texture may not flip the land/water decision: keep
                        // established land a metre above the waterline.
                        float textured = synthetic + texture;
                        if (synthetic > SmallIslandWaterline)
                        {
                            textured = Math.Max(
                                textured, SmallIslandWaterline + 0.005f);
                        }
                        synthetic = Math.Min(textured, SmallIslandFloor);
                        // Vanilla-style flattening keeps the island a lowland
                        // and makes the beach just above the water wide.
                        synthetic = SmallIslandLowland(synthetic);
                    }
                    // The beach slope belongs to the coast too: keep the open
                    // water genuinely deep instead of lifting the whole cleared
                    // ring towards the surface (which covered it in waves).
                    synthetic = MathUtil.Lerp(
                        synthetic, SmallIslandBeachSlope(synthetic), coastalWeight);
                    // Blend the original terrain back in only beyond the clearance
                    // radius, leaving a wide ring of open water around the island.
                    value = ShapeSmallCluster(value, synthetic, distance, clearanceRadius);
                }
            }

            value -= 0.07f;

            float firstBand = _noise.Perlin(
                nx * 0.002 * 0.25 * frequency + 0.123,
                ny * 0.002 * 0.25 * frequency + 0.15123);
            float secondBand = _noise.Perlin(
                nx * 0.002 * 0.25 * frequency + 0.321,
                ny * 0.002 * 0.25 * frequency + 0.231);
            float band = 1f - MathUtil.LerpStep(
                0.02f, 0.12f, Math.Abs(firstBand - secondBand));
            band *= MathUtil.SmoothStep(744f, 1000f, distance);
            // The vanilla river band can cut a deep channel right at the shore;
            // keep it off the start island.
            band *= SmallStartRiverWeight(wx, wy);
            value *= 1f - band;

            if (distance > OceanEdgeStart)
            {
                float t = MathUtil.LerpStep(OceanEdgeStart, OceanEdgeEnd, distance);
                value = MathUtil.Lerp(value, -0.2f, t);
                if (distance > OceanEdgeInner)
                {
                    float t2 = MathUtil.LerpStep(OceanEdgeInner, OceanEdgeEnd, distance);
                    value = MathUtil.Lerp(value, -2f, t2);
                }
                return value;
            }

            if (distance < _config.MinMountainDistance && value > MountainProtectStart)
            {
                float t = MathUtil.Clamp01(
                    (value - MountainProtectStart) / MountainProtectSpan);
                value = MathUtil.Lerp(
                    MathUtil.Lerp(MountainProtectStart, MountainProtectCap, t),
                    value,
                    MathUtil.LerpStep(
                        _config.MinMountainDistance - 400f,
                        _config.MinMountainDistance,
                        distance));
            }

            return value;
        }
    }
}
