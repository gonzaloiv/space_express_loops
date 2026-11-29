using System.Collections.Generic;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleShipRescueExtensions
    {
        // Take the first runs the brief's relation allows between every pair of ships.
        public static PuzzleShip[] SelectShips(
            this IReadOnlyList<PuzzleShipRescue> rescued, FleetField fleet, PuzzleBrief brief)
        {
            if (rescued == null)
                return null;

            PuzzleShip[] ships = new PuzzleShip[brief.Ships];
            int taken = 0;
            for (int i = 0; i < rescued.Count && taken < brief.Ships; i++)
            {
                if (Used(brief.Relation, ships, taken, rescued[i]))
                    continue;

                ships[taken] = new PuzzleShip
                {
                    origin = rescued[i].Origin,
                    destination = rescued[i].Destination,
                    captureRadius = fleet.CaptureRadiusAt(rescued[i].Destination)
                };
                taken++;
            }

            return taken == brief.Ships ? ships : null;
        }

        public static bool RelationHolds(PuzzleShip[] ships, PuzzleShipRelation relation)
        {
            if (ships == null || ships.Length == 0)
                return false;

            for (int i = 0; i < ships.Length; i++)
            {
                for (int j = i + 1; j < ships.Length; j++)
                {
                    if (!PuzzleMultiShipBake.Allowed(
                            relation, ships[i].origin, ships[i].destination,
                            ships[j].origin, ships[j].destination))
                        return false;
                }
            }

            return true;
        }

        private static bool Used(
            PuzzleShipRelation relation, PuzzleShip[] ships, int taken, PuzzleShipRescue rescue)
        {
            for (int i = 0; i < taken; i++)
            {
                if (!PuzzleMultiShipBake.Allowed(
                        relation, ships[i].origin, ships[i].destination,
                        rescue.Origin, rescue.Destination))
                    return true;
            }

            return false;
        }
    }
}
