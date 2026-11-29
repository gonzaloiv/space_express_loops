using System.Collections.Generic;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleAnchorCheck
    {
        private const float EndpointTolerance = 0.000001f;

        public static void Check(
            PuzzleData puzzle, PuzzleJobContract contract, List<string> failures)
        {
            PuzzleSource[] sources = puzzle.sources ?? System.Array.Empty<PuzzleSource>();
            int anchors = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i].centreOnly || !sources[i].fixedMass)
                    continue;

                anchors++;
                CheckAnchor(sources[i], puzzle, failures);
            }

            if (anchors != contract.Anchors)
                failures.Add($"anchors {anchors}, expected {contract.Anchors}");
        }

        private static void CheckAnchor(
            PuzzleSource anchor, PuzzleData puzzle, List<string> failures)
        {
            if (IsEndpoint(anchor.home, puzzle))
                failures.Add("anchor is a ship endpoint");
            if (!OnAnyChord(anchor, puzzle))
                failures.Add("anchor is off the chord");
        }

        private static bool IsEndpoint(Vector3 home, PuzzleData puzzle)
        {
            PuzzleEndpoints endpoints = puzzle.Endpoints;
            for (int i = 0; i < endpoints.Count; i++)
            {
                if ((home - endpoints[i]).sqrMagnitude < EndpointTolerance)
                    return true;
            }

            return false;
        }

        private static bool OnAnyChord(PuzzleSource anchor, PuzzleData puzzle)
        {
            float radius = anchor.scale * 0.5f;
            if (puzzle.ships != null && puzzle.ships.Length > 0)
            {
                for (int i = 0; i < puzzle.ships.Length; i++)
                {
                    if (PuzzleRunGeometry.IsOnChord(
                            anchor.home, radius,
                            puzzle.ships[i].origin, puzzle.ships[i].destination))
                        return true;
                }

                return false;
            }

            return PuzzleRunGeometry.IsOnChord(
                anchor.home, radius, puzzle.origin, puzzle.destination);
        }
    }
}
