using System.Collections.Generic;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    // The ordered source pairs a scan walks: every valid planet pair, or only the chosen ships.
    public sealed class PuzzleShipRuns
    {
        public readonly int[] From;
        public readonly int[] To;

        public int Count => From.Length;

        private PuzzleShipRuns(int[] from, int[] to)
        {
            From = from;
            To = to;
        }

        public static PuzzleShipRuns Build(FleetField fleet, IReadOnlyList<PuzzleShip> ships)
        {
            List<int> from = new();
            List<int> to = new();
            if (ships == null || ships.Count == 0)
                All(fleet, from, to);
            else
                Chosen(fleet, ships, from, to);

            return new PuzzleShipRuns(from.ToArray(), to.ToArray());
        }

        private static void All(FleetField fleet, List<int> from, List<int> to)
        {
            for (int i = 0; i < fleet.Sources.Length; i++)
            {
                for (int j = 0; j < fleet.Sources.Length; j++)
                {
                    if (IsRun(fleet, i, j))
                        Add(from, to, i, j);
                }
            }
        }

        private static void Chosen(
            FleetField fleet, IReadOnlyList<PuzzleShip> ships, List<int> from, List<int> to)
        {
            for (int k = 0; k < ships.Count; k++)
            {
                int i = HomeIndex(fleet, ships[k].origin);
                int j = HomeIndex(fleet, ships[k].destination);
                if (i >= 0 && j >= 0 && IsRun(fleet, i, j))
                    Add(from, to, i, j);
            }
        }

        private static void Add(List<int> from, List<int> to, int i, int j)
        {
            for (int k = 0; k < from.Count; k++)
            {
                if (from[k] == i && to[k] == j)
                    return;
            }

            from.Add(i);
            to.Add(j);
        }

        private static int HomeIndex(FleetField fleet, Vector3 home)
        {
            for (int i = 0; i < fleet.Sources.Length; i++)
            {
                if ((fleet.Sources[i].home - home).sqrMagnitude < 1e-6f)
                    return i;
            }

            return -1;
        }

        private static bool IsRun(FleetField fleet, int i, int j) =>
            i != j && !fleet.Sources[i].centreOnly && !fleet.Sources[j].centreOnly;
    }
}
