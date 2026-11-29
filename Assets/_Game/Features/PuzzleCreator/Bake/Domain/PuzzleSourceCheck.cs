using System.Collections.Generic;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleSourceCheck
    {
        public static void Check(
            PuzzleData puzzle, PuzzleZone[] solution, PuzzleJobContract contract,
            List<string> failures)
        {
            PuzzleSource[] sources = puzzle.sources ?? System.Array.Empty<PuzzleSource>();
            int sun = SunIndex(sources);
            bool hasSun = sun >= 0;
            CheckSun(sources, puzzle, contract, failures);
            CheckPlanetCount(sources, hasSun, contract, failures);
            CheckSolution(puzzle, solution, contract, failures);
            CheckBlockers(sources, sun, puzzle, contract, failures);
            PuzzleAnchorCheck.Check(puzzle, contract, failures);
            PuzzleRepulsorCheck.Check(puzzle, solution, contract, failures);
        }

        private static void CheckSun(
            PuzzleSource[] sources, PuzzleData puzzle, PuzzleJobContract contract,
            List<string> failures)
        {
            int sun = SunIndex(sources);
            bool hasSun = sun >= 0;
            if (hasSun != contract.HasSun)
                failures.Add($"sun {hasSun}, expected {contract.HasSun}");
            if (!hasSun)
                return;

            bool onChord = OnChord(sources[sun], puzzle);
            if (onChord != contract.SunOnChord)
                failures.Add($"sun on chord {onChord}, expected {contract.SunOnChord}");
            PuzzleSunPlacementCheck.Check(sources, sun, contract.SunPlacement, failures);
        }

        private static void CheckPlanetCount(
            PuzzleSource[] sources, bool hasSun, PuzzleJobContract contract,
            List<string> failures)
        {
            int planets = sources.Length - (hasSun ? 1 : 0);
            if (planets != contract.PlanetCount)
                failures.Add($"planets {planets}, expected {contract.PlanetCount}");
        }

        private static void CheckSolution(
            PuzzleData puzzle, PuzzleZone[] solution, PuzzleJobContract contract,
            List<string> failures)
        {
            if (solution == null || solution.Length == 0)
                failures.Add("no solution zones");
            else if (!PuzzleSunRuleCheck.Matches(puzzle, solution, contract.SunRule))
                failures.Add($"sun rule {contract.SunRule} failed");
        }

        private static void CheckBlockers(
            PuzzleSource[] sources, int sun, PuzzleData puzzle, PuzzleJobContract contract,
            List<string> failures)
        {
            int blockers = contract.Ships > 1 && contract.Mechanism == PuzzleMechanism.Clear
                ? PuzzleRunBlockers.SharedCount(sources, sun, puzzle)
                : PuzzleRunBlockers.Count(sources, sun, puzzle);
            if (blockers < contract.MinBlockers)
                failures.Add($"blockers {blockers}, expected at least {contract.MinBlockers}");
        }

        public static bool SunOnChord(PuzzleData puzzle)
        {
            PuzzleSource[] sources = puzzle.sources ?? System.Array.Empty<PuzzleSource>();
            int sun = SunIndex(sources);
            return sun >= 0 && OnChord(sources[sun], puzzle);
        }

        private static int SunIndex(PuzzleSource[] sources)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i].centreOnly)
                    return i;
            }

            return -1;
        }

        private static bool OnChord(PuzzleSource sun, PuzzleData puzzle)
        {
            float radius = sun.scale * 0.5f;
            float band = radius * PuzzleRunChoice.SunBlockBandFactor;
            if (puzzle.ships != null && puzzle.ships.Length > 0)
            {
                for (int i = 0; i < puzzle.ships.Length; i++)
                {
                    if (PuzzleRunGeometry.DistanceToSegment(
                            sun.home, puzzle.ships[i].origin, puzzle.ships[i].destination) < band)
                        return true;
                }

                return false;
            }

            return PuzzleRunGeometry.DistanceToSegment(
                sun.home, puzzle.origin, puzzle.destination) < band;
        }
    }
}
