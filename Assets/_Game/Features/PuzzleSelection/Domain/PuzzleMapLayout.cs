using System.Collections.Generic;
using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection
{
    public readonly struct PuzzleMapLayout
    {
        private const float GoldenAngle = 2.39996323f;
        // Neighbouring systems sit this many chords apart on the arc. At 1 their rims overlap (the gap is
        // negative); 1.3 sets them just apart.
        public const float ArcSpacing = 1.3f;
        // A system's radius holds the story's density: `radius` is the spread of this many jobs, so a
        // chapter added after the story widens the map instead of squeezing every system.
        public const int DensityJobs = 21;
        // Keeps a large system's outer jobs within seated reach; past it the system packs tighter.
        public const float MaxSystemRadius = 0.21f;
        // Rim to rim between neighbouring systems. At -0.05 the rims overlapped, and on the five-system
        // map (story, board, unmapped) a spiral's turn brought two chapters' jobs 0.055 apart.
        public const float SystemGap = 0f;

        private readonly Vector3[] positions;
        private readonly Vector3[] centres;
        private readonly float[] radii;

        private PuzzleMapLayout(Vector3[] positions, Vector3[] centres, float[] radii)
        {
            this.positions = positions;
            this.centres = centres;
            this.radii = radii;
        }

        public int Count => positions != null ? positions.Length : 0;

        public int SystemCount => centres != null ? centres.Length : 0;

        // The seat behind the map's origin, in map units: 0.5 m at the map root's 1.05 scale. The root
        // rests 0.05 m ahead of the job's field, which opens 0.45 m away. Move the two together.
        public static Vector3 Seat => new(0f, 0f, -0.4762f);

        public Vector3 At(int index) =>
            positions != null && index >= 0 && index < positions.Length
                ? positions[index]
                : Vector3.zero;

        public Vector3 Centre(int system) =>
            centres != null && system >= 0 && system < centres.Length ? centres[system] : Vector3.zero;

        public float Radius(int system) =>
            radii != null && system >= 0 && system < radii.Length ? radii[system] : 0f;

        public static PuzzleMapLayout Galaxy(int count, float radius = 0.24f, float height = 0f)
        {
            if (count <= 0)
                return new PuzzleMapLayout(
                    System.Array.Empty<Vector3>(), System.Array.Empty<Vector3>(), System.Array.Empty<float>());

            Vector3[] result = new Vector3[count];
            Spiral(result, 0, count, Vector3.zero, radius, height);
            return new PuzzleMapLayout(result, new[] { Vector3.zero }, new[] { Mathf.Max(radius, 0.01f) });
        }

        // One small spiral per chapter, placed on an arc around the seat with a gap between them; the
        // arc's span is centred on the map's front axis. Each spiral keeps the story's density (its
        // area grows with its job count, up to MaxSystemRadius), so the dioramas sit as far apart
        // however many systems the map holds; one chapter is the plain galaxy.
        public static PuzzleMapLayout Systems(
            IReadOnlyList<int> sizes, float radius = 0.24f, float gap = SystemGap) =>
            Systems(sizes, Seat, radius, gap);

        public static PuzzleMapLayout Systems(
            IReadOnlyList<int> sizes, Vector3 seat, float radius, float gap)
        {
            int total = Total(sizes);
            if (sizes == null || sizes.Count <= 1 || total <= 0)
                return Galaxy(total, radius);

            Vector3[] centres = new Vector3[sizes.Count];
            float[] radii = new float[sizes.Count];
            FillRadii(sizes, Mathf.Max(radius, 0.01f), radii);
            PlaceOnArc(sizes, seat, gap, centres, radii);

            Vector3[] result = new Vector3[total];
            int start = 0;
            for (int i = 0; i < sizes.Count; i++)
            {
                Spiral(result, start, sizes[i], centres[i], radii[i], 0f);
                start += Mathf.Max(sizes[i], 0);
            }

            return new PuzzleMapLayout(result, centres, radii);
        }

        public static float SystemRadius(int size, float radius = 0.24f) =>
            Mathf.Min(radius * Mathf.Sqrt(Mathf.Max(size, 1) / (float)DensityJobs), MaxSystemRadius);

        private static void FillRadii(IReadOnlyList<int> sizes, float radius, float[] radii)
        {
            for (int i = 0; i < sizes.Count; i++)
                radii[i] = SystemRadius(sizes[i], radius);
        }

        private static void PlaceOnArc(
            IReadOnlyList<int> sizes, Vector3 seat, float gap, Vector3[] centres, float[] radii)
        {
            float arcRadius = Mathf.Max(seat.magnitude, 0.01f);
            float span = 0f;
            for (int i = 1; i < sizes.Count; i++)
                span += ArcAngle(Chord(radii, i, gap), arcRadius);

            float angle = -span * 0.5f;
            for (int i = 0; i < sizes.Count; i++)
            {
                if (i > 0)
                    angle += ArcAngle(Chord(radii, i, gap), arcRadius);
                centres[i] = seat + ArcPoint(angle, arcRadius);
            }
        }

        private static Vector3 ArcPoint(float angle, float radius) =>
            new(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);

        private static float ArcAngle(float chord, float radius) =>
            2f * Mathf.Asin(Mathf.Clamp(chord * ArcSpacing / (2f * radius), 0f, 1f));

        private static float Chord(float[] radii, int index, float gap) =>
            Mathf.Max(radii[index - 1] + gap + radii[index], 0f);

        private static void Spiral(
            Vector3[] result, int start, int count, Vector3 centre, float radius, float height)
        {
            float safeRadius = Mathf.Max(radius, 0.01f);
            float safeHeight = Mathf.Max(height, 0f);
            for (int i = 0; i < count; i++)
            {
                float t = count <= 1 ? 0f : (i + 0.5f) / count;
                float r = safeRadius * Mathf.Sqrt(t);
                float angle = i * GoldenAngle;
                float y = Mathf.Sin(angle * 2f) * safeHeight * (1f - t);
                result[start + i] = centre + new Vector3(Mathf.Cos(angle) * r, y, Mathf.Sin(angle) * r);
            }
        }

        private static int Total(IReadOnlyList<int> sizes)
        {
            int total = 0;
            if (sizes == null)
                return total;

            for (int i = 0; i < sizes.Count; i++)
                total += Mathf.Max(sizes[i], 0);
            return total;
        }
    }
}
