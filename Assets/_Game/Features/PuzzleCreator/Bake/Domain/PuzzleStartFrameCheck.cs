using System.Collections.Generic;
using DigitalLove.Game.Spatial;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    // A movable job's shipped frame must be the one Place would pick, wrap a scalable body, keep
    // clear of every ship's endpoints, and still need moving: scaling it in place must not solve the
    // job.
    public static class PuzzleStartFrameCheck
    {
        public static void CheckMovable(
            PuzzleData puzzle, PuzzleJobContract contract, PuzzleSimSettings? settings,
            List<string> failures)
        {
            if (!HasFrame(puzzle, failures))
                return;

            PuzzleFrame frame = puzzle.frames[0];
            if (!CheckCoverage(puzzle, frame, settings, failures))
                return;

            if (!AtPlacedSpot(puzzle, contract, settings, frame, failures))
                return;

            if (!CheckEndpoint(puzzle, failures))
                return;

            CheckSolvesInPlace(puzzle, frame, settings, failures);
        }

        private static bool CheckCoverage(
            PuzzleData puzzle, PuzzleFrame frame, PuzzleSimSettings? settings,
            List<string> failures)
        {
            if (CoversScalable(puzzle, frame, settings))
                return true;

            failures.Add("start frame covers no scalable body");
            return false;
        }

        private static bool CheckEndpoint(PuzzleData puzzle, List<string> failures)
        {
            if (!CoversEndpoint(puzzle))
                return true;

            failures.Add("start frame covers an endpoint");
            return false;
        }

        private static void CheckSolvesInPlace(
            PuzzleData puzzle, PuzzleFrame frame, PuzzleSimSettings? settings,
            List<string> failures)
        {
            if (settings.HasValue
                && PuzzleStartFrame.SolvesInPlace(puzzle, settings.Value, frame.centre, frame.size))
                failures.Add("the start solves in place");
        }

        private static bool HasFrame(PuzzleData puzzle, List<string> failures)
        {
            if (puzzle.frames != null && puzzle.frames.Length > 0)
                return true;

            failures.Add("no start frame");
            return false;
        }

        private static bool CoversScalable(
            PuzzleData puzzle, PuzzleFrame frame, PuzzleSimSettings? settings)
        {
            if (puzzle.sources == null || puzzle.sources.Length == 0)
                return false;

            float falloff = settings.HasValue ? settings.Value.ZoneFalloff : 0f;
            SpaceZone zone = new(frame.centre, frame.BoxSize * 0.5f, 1f, falloff);
            return zone.CoversScalable(SourceSpecs.ForCoverage(puzzle.sources));
        }

        private static bool AtPlacedSpot(
            PuzzleData puzzle, PuzzleJobContract contract, PuzzleSimSettings? settings,
            PuzzleFrame frame, List<string> failures)
        {
            // Placement depends on solves-in-place, which needs sim settings; the shipped job check
            // always passes them. Without them only the raw spot is knowable, so the comparison is
            // skipped.
            if (!settings.HasValue)
                return true;

            Vector3 spot = PuzzleFieldBake.StartSpot(puzzle, contract.StartRule);
            Vector3 expected = PuzzleStartFrame.Place(puzzle, settings.Value, spot, frame.size);
            if ((frame.centre - expected).sqrMagnitude <= 0.000001f)
                return true;

            failures.Add($"start frame {frame.centre}, expected {expected}");
            return false;
        }

        public static bool CoversEndpoint(PuzzleData puzzle)
        {
            if (puzzle.frames == null || puzzle.frames.Length == 0)
                return false;

            PuzzleZone frame = new()
            {
                centre = puzzle.frames[0].centre,
                halfExtents = puzzle.frames[0].BoxSize * 0.5f,
                scale = 1f
            };
            PuzzleEndpoints endpoints = puzzle.Endpoints;
            for (int i = 0; i < endpoints.Count; i++)
            {
                if (frame.Contains(endpoints[i]))
                    return true;
            }

            return false;
        }
    }
}
