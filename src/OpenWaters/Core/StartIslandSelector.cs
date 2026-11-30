using System;
using System.Collections.Generic;

namespace OpenWaters
{
    internal struct IslandCandidate
    {
        public int Id;
        public int Cells;
        public int MinX;
        public int MaxX;
        public int MinY;
        public int MaxY;
    }

    internal sealed class StartIslandSelection
    {
        public int StartId = -1;
        public readonly List<int> AbsorbedIds = new List<int>();
    }

    internal static class StartIslandSelector
    {
        private const int MaxClusterIslands = 4;
        private const int MaxClusterCellFactor = 4;

        public static StartIslandSelection Select(
            IslandCandidate[] islands,
            int anchorId,
            float anchorX,
            float anchorY,
            int minCells,
            float cellSize,
            float radius,
            float searchRadius,
            float seamRadius)
        {
            StartIslandSelection result = new StartIslandSelection();
            IslandCandidate anchor = Find(islands, anchorId);
            float seamSqr = seamRadius * seamRadius;

            if (anchorId >= 0 && anchor.Cells >= minCells)
            {
                result.StartId = anchorId;
            }
            else
            {
                float best = float.MaxValue;
                float searchSqr = searchRadius * searchRadius;
                foreach (IslandCandidate info in islands)
                {
                    if (info.Cells < minCells)
                    {
                        continue;
                    }
                    if (anchorId >= 0 && BBoxDistanceSqr(anchor, info, cellSize, radius) > seamSqr)
                    {
                        continue;
                    }
                    float minX = info.MinX * cellSize - radius;
                    float maxX = (info.MaxX + 1) * cellSize - radius;
                    float minY = info.MinY * cellSize - radius;
                    float maxY = (info.MaxY + 1) * cellSize - radius;
                    float dx = Math.Max(0f, Math.Max(minX - anchorX, anchorX - maxX));
                    float dy = Math.Max(0f, Math.Max(minY - anchorY, anchorY - maxY));
                    float distance = dx * dx + dy * dy;
                    if (distance < best && distance <= searchSqr)
                    {
                        best = distance;
                        result.StartId = info.Id;
                    }
                }
            }

            if (result.StartId < 0 && anchorId >= 0)
            {
                result.StartId = anchorId;
            }
            if (result.StartId < 0)
            {
                // Anchor is in water and no island qualifies on its own; seed the
                // small-island cluster with the largest component.
                int largestCells = -1;
                foreach (IslandCandidate info in islands)
                {
                    if (info.Cells > largestCells)
                    {
                        largestCells = info.Cells;
                        result.StartId = info.Id;
                    }
                }
            }
            if (result.StartId < 0)
            {
                return result;
            }

            IslandCandidate primary = Find(islands, result.StartId);
            List<int> cluster = new List<int> { primary.Id };
            int clusterCells = primary.Cells;

            if (primary.Cells >= minCells)
            {
                // A large starting island absorbs every small island touching it,
                // not only the one that happened to contain the anchor.
                foreach (IslandCandidate info in islands)
                {
                    if (info.Id == primary.Id || info.Cells >= minCells)
                    {
                        continue;
                    }
                    if (BBoxDistanceSqr(primary, info, cellSize, radius) <= seamSqr)
                    {
                        cluster.Add(info.Id);
                    }
                }
            }
            else
            {
                // No large island was found: chain neighbouring small islands into
                // one capped cluster so an archipelago can qualify as a start.
                Queue<int> pending = new Queue<int>();
                pending.Enqueue(primary.Id);
                HashSet<int> visited = new HashSet<int> { primary.Id };
                while (pending.Count > 0 && cluster.Count < MaxClusterIslands)
                {
                    IslandCandidate current = Find(islands, pending.Dequeue());
                    foreach (IslandCandidate info in islands)
                    {
                        if (visited.Contains(info.Id) || info.Cells >= minCells)
                        {
                            continue;
                        }
                        if (clusterCells + info.Cells > minCells * MaxClusterCellFactor)
                        {
                            continue;
                        }
                        if (BBoxDistanceSqr(current, info, cellSize, radius) > seamSqr)
                        {
                            continue;
                        }
                        visited.Add(info.Id);
                        cluster.Add(info.Id);
                        clusterCells += info.Cells;
                        pending.Enqueue(info.Id);
                        if (cluster.Count >= MaxClusterIslands)
                        {
                            break;
                        }
                    }
                }
                if (clusterCells >= minCells)
                {
                    IslandCandidate largest = primary;
                    foreach (int id in cluster)
                    {
                        IslandCandidate info = Find(islands, id);
                        if (info.Cells > largest.Cells)
                        {
                            largest = info;
                        }
                    }
                    result.StartId = largest.Id;
                }
            }

            foreach (int id in cluster)
            {
                if (id != result.StartId && !result.AbsorbedIds.Contains(id))
                {
                    result.AbsorbedIds.Add(id);
                }
            }
            return result;
        }

        private static IslandCandidate Find(IslandCandidate[] islands, int id)
        {
            foreach (IslandCandidate info in islands)
            {
                if (info.Id == id)
                {
                    return info;
                }
            }
            return default;
        }

        private static float BBoxDistanceSqr(
            IslandCandidate first,
            IslandCandidate second,
            float cellSize,
            float radius)
        {
            float firstMinX = first.MinX * cellSize - radius;
            float firstMaxX = (first.MaxX + 1) * cellSize - radius;
            float firstMinY = first.MinY * cellSize - radius;
            float firstMaxY = (first.MaxY + 1) * cellSize - radius;
            float secondMinX = second.MinX * cellSize - radius;
            float secondMaxX = (second.MaxX + 1) * cellSize - radius;
            float secondMinY = second.MinY * cellSize - radius;
            float secondMaxY = (second.MaxY + 1) * cellSize - radius;
            float dx = Math.Max(0f, Math.Max(firstMinX - secondMaxX, secondMinX - firstMaxX));
            float dy = Math.Max(0f, Math.Max(firstMinY - secondMaxY, secondMinY - firstMaxY));
            return dx * dx + dy * dy;
        }
    }
}
