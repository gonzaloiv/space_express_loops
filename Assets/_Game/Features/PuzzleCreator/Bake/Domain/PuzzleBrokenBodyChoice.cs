using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleBrokenBodyChoice
    {
        public static bool Mark(
            PuzzleSource[] sources, Vector3 from, Vector3 to, int count) =>
            Mark(sources, new[] { new PuzzleShip { origin = from, destination = to } }, count);

        public static bool Mark(PuzzleSource[] sources, PuzzleShip[] runs, int count)
        {
            if (count <= 0)
                return true;
            if (sources == null || runs == null || runs.Length == 0)
                return false;
            if (CountEligible(sources, runs) < count)
                return false;

            MarkFirst(sources, runs, count);
            return true;
        }

        private static int CountEligible(PuzzleSource[] sources, PuzzleShip[] runs)
        {
            int available = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                if (Eligible(sources[i], runs))
                    available++;
            }

            return available;
        }

        private static void MarkFirst(PuzzleSource[] sources, PuzzleShip[] runs, int count)
        {
            int marked = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                if (!Eligible(sources[i], runs))
                    continue;

                sources[i].fixedMass = true;
                marked++;
                if (marked == count)
                    return;
            }
        }

        private static bool Eligible(PuzzleSource source, PuzzleShip[] runs)
        {
            if (source.fixedMass || source.centreOnly)
                return false;

            bool onChord = false;
            for (int i = 0; i < runs.Length; i++)
            {
                if (PuzzleRunGeometry.IsEndpoint(source.home, runs[i].origin, runs[i].destination))
                    return false;

                if (PuzzleRunGeometry.IsOnChord(
                        source.home, source.scale * 0.5f, runs[i].origin, runs[i].destination))
                    onChord = true;
            }

            return onChord;
        }
    }
}
