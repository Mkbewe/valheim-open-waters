using System.Collections.Generic;

namespace OpenWaters
{
    internal static class StartRegionBuilder
    {
        public static bool[] Build(
            int[] labels,
            int[] labelSizes,
            int size,
            int[] selectedLabels,
            int minCells,
            int radiusCells)
        {
            bool[] region = new bool[labels == null ? 0 : labels.Length];
            if (labels == null || labelSizes == null || selectedLabels == null)
            {
                return region;
            }

            HashSet<int> selected = new HashSet<int>(selectedLabels);
            int[] distance = new int[labels.Length];
            for (int i = 0; i < distance.Length; i++)
            {
                distance[i] = -1;
            }

            Queue<int> pending = new Queue<int>();
            for (int i = 0; i < labels.Length; i++)
            {
                if (!selected.Contains(labels[i]))
                {
                    continue;
                }
                distance[i] = 0;
                region[i] = true;
                pending.Enqueue(i);
            }

            while (pending.Count > 0)
            {
                int index = pending.Dequeue();
                if (distance[index] >= radiusCells)
                {
                    continue;
                }
                int x = index % size;
                int y = index / size;
                for (int dy = -1; dy <= 1; dy++)
                {
                    int ny = y + dy;
                    if (ny < 0 || ny >= size)
                    {
                        continue;
                    }
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx;
                        if (nx < 0 || nx >= size || (dx == 0 && dy == 0))
                        {
                            continue;
                        }
                        int next = ny * size + nx;
                        if (distance[next] >= 0)
                        {
                            continue;
                        }
                        int label = labels[next];
                        if (label >= 0 && !selected.Contains(label) &&
                            (label >= labelSizes.Length || labelSizes[label] >= minCells))
                        {
                            continue;
                        }
                        distance[next] = distance[index] + 1;
                        region[next] = true;
                        pending.Enqueue(next);
                    }
                }
            }
            return region;
        }
    }
}
