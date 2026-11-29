using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleRunGeometry
    {
        public const float PlanetBlockBandFactor = 2f;

        public static float DistanceToSegment(Vector3 point, Vector3 from, Vector3 to) =>
            SegmentGeometry.DistanceToSegment(point, from, to);

        public static bool IsOnChord(Vector3 home, float radius, Vector3 from, Vector3 to) =>
            DistanceToSegment(home, from, to) < radius * PlanetBlockBandFactor;

        public static bool IsEndpoint(Vector3 home, Vector3 from, Vector3 to) =>
            (home - from).sqrMagnitude < 0.000001f
            || (home - to).sqrMagnitude < 0.000001f;

        public static float MaxChordDeviation(TrajectoryResult result, Vector3 from, Vector3 to)
        {
            if (!result.HasPoints)
                return 0f;

            float max = 0f;
            for (int i = 0; i < result.Points.Count; i++)
                max = Mathf.Max(max, DistanceToSegment(result.Points[i], from, to));

            return max;
        }

        public static float MaxAngle(TrajectoryResult result, Vector3 from, Vector3 to)
        {
            if (!result.HasPoints || result.Points.Count < 2)
                return 0f;

            Vector3 chord = to - from;
            if (chord.sqrMagnitude < 0.0000001f)
                return 0f;

            Vector3 chordDirection = chord.normalized;
            float max = 0f;
            for (int i = 1; i < result.Points.Count; i++)
            {
                Vector3 segment = result.Points[i] - result.Points[i - 1];
                if (segment.sqrMagnitude < 0.0000001f)
                    continue;

                max = Mathf.Max(max, Vector3.Angle(chordDirection, segment));
            }

            return max;
        }
    }
}
