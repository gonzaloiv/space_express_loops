using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleBrokenBodyChoice
    {
        public static bool Mark(
            PuzzleSource[] sources, Vector3 from, Vector3 to, int count) =>
            Mark(sources, new[] { new PuzzleShip { origin = from, destination = to } }, count);

        public static bool Mark(PuzzleSource[] sources, PuzzleShip[] runs, int count) =>
            Mark(sources, runs, count, 0);

        public static bool Mark(
            PuzzleSource[] sources, PuzzleShip[] runs, int count, int anchorRank)
        {
            if (count <= 0)
                return true;
            if (sources == null || runs == null || runs.Length == 0)
                return false;
            if (anchorRank < 0)
                anchorRank = 0;
            if (CountEligible(sources, runs) < anchorRank + count)
                return false;

            MarkFirst(sources, runs, count, anchorRank);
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

        private static void MarkFirst(
            PuzzleSource[] sources, PuzzleShip[] runs, int count, int skip)
        {
            int skipped = 0;
            int marked = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                if (!Eligible(sources[i], runs))
                    continue;

                if (skipped < skip)
                {
                    skipped++;
                    continue;
                }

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

        public static bool MarkPushes(
            PuzzleSource[] sources, Vector3 from, Vector3 to, int count) =>
            MarkPushes(sources, new[] { new PuzzleShip { origin = from, destination = to } }, count);

        public static bool MarkPushes(PuzzleSource[] sources, PuzzleShip[] runs, int count)
        {
            if (count <= 0)
                return true;
            if (sources == null || runs == null || runs.Length == 0)
                return false;

            int available = CountPushEligible(sources, runs);
            if (available < count)
                return false;

            return MarkNearestPushes(sources, runs, count);
        }

        private static int CountPushEligible(PuzzleSource[] sources, PuzzleShip[] runs)
        {
            int available = 0;
            for (int i = 0; i < sources.Length; i++)
                if (EligiblePush(sources[i], runs))
                    available++;

            return available;
        }

        private static bool MarkNearestPushes(
            PuzzleSource[] sources, PuzzleShip[] runs, int count)
        {
            for (int marked = 0; marked < count; marked++)
            {
                int best = NearestPush(sources, runs);
                if (best < 0)
                    return false;

                sources[best].pushes = true;
            }

            return true;
        }

        private static int NearestPush(PuzzleSource[] sources, PuzzleShip[] runs)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < sources.Length; i++)
            {
                if (!EligiblePush(sources[i], runs))
                    continue;

                float distance = NearestRunDistance(sources[i].home, runs);
                if (distance >= bestDistance)
                    continue;

                best = i;
                bestDistance = distance;
            }

            return best;
        }

        private static bool EligiblePush(PuzzleSource source, PuzzleShip[] runs)
        {
            if (source.fixedMass || source.centreOnly || source.pushes)
                return false;

            for (int i = 0; i < runs.Length; i++)
            {
                if (PuzzleRunGeometry.IsEndpoint(source.home, runs[i].origin, runs[i].destination))
                    return false;

                if (PuzzleRunGeometry.IsOnChord(
                        source.home, source.scale * 0.5f, runs[i].origin, runs[i].destination))
                    return false;
            }

            return NearestRunDistance(source.home, runs) <= RepulsorReach.Radius(source);
        }

        private static float NearestRunDistance(Vector3 home, PuzzleShip[] runs)
        {
            float nearest = float.MaxValue;
            for (int i = 0; i < runs.Length; i++)
                nearest = Mathf.Min(
                    nearest, PuzzleRunGeometry.DistanceToSegment(home, runs[i].origin, runs[i].destination));

            return nearest;
        }

        // The shared body pass: anchors first, then repulsors, against the same chosen runs.
        public static PuzzleBakeStatus MarkBodies(
            PuzzleSource[] sources, PuzzleShip[] runs, int anchors, int pushes, int anchorRank = 0)
        {
            if (anchors > 0 && !Mark(sources, runs, anchors, anchorRank))
                return PuzzleBakeStatus.NoAnchorCandidate;

            if (pushes > 0 && !MarkPushes(sources, runs, pushes))
                return PuzzleBakeStatus.NoPushCandidate;

            if (anchors > 0 && !HasScalableSource(sources, runs))
                return PuzzleBakeStatus.NoScalablePlanet;

            return PuzzleBakeStatus.Baked;
        }

        public static int AnchorCandidates(PuzzleSource[] sources, PuzzleShip[] runs) =>
            CountEligible(sources, runs);

        public static bool HasScalableSource(PuzzleSource[] sources, PuzzleShip[] runs)
        {
            if (sources == null)
                return false;

            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i].fixedMass || sources[i].centreOnly)
                    continue;

                bool endpoint = false;
                for (int r = 0; r < runs.Length; r++)
                {
                    if (PuzzleRunGeometry.IsEndpoint(
                            sources[i].home, runs[r].origin, runs[r].destination))
                    {
                        endpoint = true;
                        break;
                    }
                }

                if (!endpoint)
                    return true;
            }

            return false;
        }
    }
}
