using System.Collections.Generic;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleRepulsorCheck
    {
        private const float PushScaleEpsilon = 0.0001f;

        public static void Check(
            PuzzleData puzzle, PuzzleZone[] solution, PuzzleJobContract contract,
            List<string> failures)
        {
            PuzzleSource[] sources = puzzle.sources ?? System.Array.Empty<PuzzleSource>();
            int pushes = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                if (!sources[i].pushes)
                    continue;

                pushes++;
                CheckOne(sources[i], puzzle, solution, contract, failures);
            }

            if (pushes != contract.Pushes)
                failures.Add($"pushes {pushes}, expected {contract.Pushes}");
        }

        private static void CheckOne(
            PuzzleSource source, PuzzleData puzzle, PuzzleZone[] solution,
            PuzzleJobContract contract, List<string> failures)
        {
            if (source.fixedMass)
                failures.Add("repulsor is an anchor");
            if (source.centreOnly)
                failures.Add("repulsor is the sun");
            if (IsEndpoint(source, puzzle))
                failures.Add("repulsor is a ship endpoint");
            if (OnAnyChord(source, puzzle))
                failures.Add("repulsor is on the chord");
            if (!WithinReach(source, puzzle))
                failures.Add("repulsor is out of reach");
            if (contract.Mechanism != PuzzleMechanism.Any && !AnswerChanges(source, solution))
                failures.Add("the answer misses the pushed body");
        }

        private static bool IsEndpoint(PuzzleSource source, PuzzleData puzzle)
        {
            if (puzzle.ships != null && puzzle.ships.Length > 0)
            {
                for (int i = 0; i < puzzle.ships.Length; i++)
                {
                    if (PuzzleRunGeometry.IsEndpoint(
                            source.home, puzzle.ships[i].origin, puzzle.ships[i].destination))
                        return true;
                }

                return false;
            }

            return PuzzleRunGeometry.IsEndpoint(source.home, puzzle.origin, puzzle.destination);
        }

        private static bool OnAnyChord(PuzzleSource source, PuzzleData puzzle) =>
            AnyRun(source, puzzle, true);

        private static bool WithinReach(PuzzleSource source, PuzzleData puzzle) =>
            AnyRun(source, puzzle, false);

        private static bool AnyRun(PuzzleSource source, PuzzleData puzzle, bool onChord)
        {
            float radius = source.scale * 0.5f;
            float reach = RepulsorReach.Radius(source);
            if (puzzle.ships != null && puzzle.ships.Length > 0)
            {
                for (int i = 0; i < puzzle.ships.Length; i++)
                {
                    if (Matches(source, radius, reach, onChord,
                            puzzle.ships[i].origin, puzzle.ships[i].destination))
                        return true;
                }

                return false;
            }

            return Matches(
                source, radius, reach, onChord, puzzle.origin, puzzle.destination);
        }

        private static bool Matches(
            PuzzleSource source, float radius, float reach, bool onChord,
            Vector3 from, Vector3 to)
        {
            float distance = PuzzleRunGeometry.DistanceToSegment(source.home, from, to);
            return onChord
                ? distance < radius * PuzzleRunGeometry.PlanetBlockBandFactor
                : distance <= reach;
        }

        // The fleet search's role tie: a non-Any answer must edit at least one pushed body. No pushes
        // is vacuously true, so the shared check can run for every non-Any fleet.
        public static bool ChangesPushes(PuzzleData puzzle, PuzzleZone[] solution)
        {
            PuzzleSource[] sources = puzzle.sources ?? System.Array.Empty<PuzzleSource>();
            bool any = false;
            for (int i = 0; i < sources.Length; i++)
            {
                if (!sources[i].pushes || sources[i].fixedMass || sources[i].centreOnly)
                    continue;

                any = true;
                if (AnswerChanges(sources[i], solution))
                    return true;
            }

            return !any;
        }

        private static bool AnswerChanges(PuzzleSource source, PuzzleZone[] solution)
        {
            if (solution == null)
                return false;

            for (int i = 0; i < solution.Length; i++)
            {
                float factor = solution[i].ToSpaceZone().FactorAt(source.home);
                if (Mathf.Abs(factor - 1f) > PushScaleEpsilon)
                    return true;
            }

            return false;
        }
    }
}
