using Unity.Collections;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // Draws the field's wells on the lattice: every point is pulled toward each source, the way the
    // ship is. The direction is the physics'; the depth is compressed (√strength over a distance
    // softened by the source's radius) so the sun does not swamp the planets. A pull never reaches a
    // source's surface, and a point already inside any source stays put. With a baseline (the field
    // at the job's start) only the change is drawn: the start is flat, and a grown planet's well
    // appears while a shrunk one's flattens. The sources are native so the Burst lattice job runs this
    // same code: no sources draw no wells, and an empty baseline draws every well. Both views must be
    // created (a job refuses an unassigned container), so "none" is an empty array, not a default.
    public readonly struct WellPull
    {
        // A cap of 1 would let a node land on the surface; the cap stays just short of it.
        public const float MaxFractionCap = 0.95f;

        private readonly NativeArray<SpaceSource>.ReadOnly sources;
        private readonly NativeArray<SpaceSource>.ReadOnly baseline;
        private readonly float gain;
        private readonly float maxFraction;

        public WellPull(
            NativeArray<SpaceSource>.ReadOnly sources, NativeArray<SpaceSource>.ReadOnly baseline,
            float gain, float maxFraction)
        {
            this.sources = sources;
            this.baseline = baseline;
            this.gain = Mathf.Max(gain, 0f);
            this.maxFraction = Mathf.Clamp(maxFraction, 0f, MaxFractionCap);
        }

        public Vector3 Pull(Vector3 point)
        {
            if (sources.Length == 0 || InsideAny(point))
                return point;

            Vector3 shift = Shift(sources, point) - Shift(baseline, point);

            return point + shift * Reach(point, shift);
        }

        private Vector3 Shift(NativeArray<SpaceSource>.ReadOnly field, Vector3 point)
        {
            Vector3 shift = Vector3.zero;
            for (int i = 0; i < field.Length; i++)
                shift += Toward(field[i], point);

            return shift;
        }

        private bool InsideAny(Vector3 point)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                if ((point - sources[i].Position).sqrMagnitude <= sources[i].Radius * sources[i].Radius)
                    return true;
            }

            return false;
        }

        // How much of the summed shift the point may take: each pull is capped alone, but the sum of
        // a far, strong source and a near one can still carry a point through the near one. The move
        // stops where it would come closer to any source than its own cap allows.
        private float Reach(Vector3 point, Vector3 shift)
        {
            float a = shift.sqrMagnitude;
            if (a <= 0f)
                return 1f;

            float reach = 1f;
            for (int i = 0; i < sources.Length; i++)
                reach = Mathf.Min(reach, ReachPast(sources[i], point, shift, a));

            return reach;
        }

        // The first fraction of the move at which the point touches the source's keep-away sphere
        // (radius plus the gap the cap leaves), or 1 if it never does.
        private float ReachPast(SpaceSource source, Vector3 point, Vector3 shift, float a)
        {
            Vector3 fromSource = point - source.Position;
            float gap = fromSource.magnitude - source.Radius;
            if (gap <= 0f)
                return 1f;

            float keep = source.Radius + (1f - maxFraction) * gap;
            float b = 2f * Vector3.Dot(fromSource, shift);
            float c = fromSource.sqrMagnitude - keep * keep;
            float discriminant = b * b - 4f * a * c;
            if (b >= 0f || discriminant < 0f)
                return 1f;

            float first = (-b - Mathf.Sqrt(discriminant)) / (2f * a);
            return first >= 0f && first < 1f ? first : 1f;
        }

        private Vector3 Toward(SpaceSource source, Vector3 point)
        {
            Vector3 offset = source.Position - point;
            float distance = offset.magnitude;
            float gap = distance - source.Radius;
            if (gap <= 0f || source.Strength == 0f)
                return Vector3.zero;

            bool repels = source.Strength < 0f;
            float softened = Mathf.Sqrt(distance * distance + source.Radius * source.Radius);
            float depth = gain * Mathf.Sqrt(Mathf.Abs(source.Strength)) / softened;
            float cap = repels ? maxFraction * distance : maxFraction * gap;
            float move = Mathf.Min(depth, cap);
            return offset * ((repels ? -move : move) / distance);
        }
    }
}
