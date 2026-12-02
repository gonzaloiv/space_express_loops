using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // The cube the grid and lattice are framed to: every planet, and every run's endpoints.
    public static class FieldFrame
    {
        private const float Padding = 0.02f;

        // The vertical edge the entropy post stands on, as x/z signs of the frame: back-left, inside the
        // seated player's view of the field. The post and the prompts that point at it share it.
        public static readonly Vector2 MeterEdge = new(-1f, 1f);

        // A point on the meter edge at a height (y offset from the frame centre), pushed sideways by an
        // outset: out of the field's silhouette from the seat, not further back.
        public static Vector3 OnMeterEdge(float half, float y, float outset) =>
            new(MeterEdge.x * (half + outset), y, MeterEdge.y * half);

        public static void Measure(SpaceShapingSession session, out Vector3 centre, out float half)
        {
            BoundsBuilder builder = new();
            builder.AddPoint(session.Origin);
            builder.AddPoint(session.Destination);
            for (int i = 0; i < session.SourceCount; i++)
                builder.AddSphere(session.Home(i), session.HomeScale(i) * 0.5f);

            for (int i = 0; i < session.ShipCount; i++)
            {
                builder.AddPoint(session.Ship(i).Origin);
                builder.AddPoint(session.Ship(i).Destination);
            }

            builder.TryGet(out centre, out half);
            half += Padding;
        }
    }
}
