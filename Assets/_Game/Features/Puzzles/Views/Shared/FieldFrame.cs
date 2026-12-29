using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // The cube the grid and lattice are framed to: every planet, and every run's endpoints.
    public static class FieldFrame
    {
        private const float Padding = 0.02f;

        // The entropy bar's gap above the tallest planet or endpoint: room for a planet's name.
        private const float MeterGap = 0.03f;

        // A point on the entropy bar, which lies along the field's back just above its planets: its
        // distance from the middle (left to right) and its rise above the bar. The bar and the prompts
        // that point at it share it.
        public static Vector3 OnMeterBar(float half, float height, float along, float rise) =>
            new(along, height + rise, half);

        // The bar's height above the frame's centre. It follows the planets, not the frame's top: the
        // grid fades out away from them, so up there the bar floats over nothing.
        public static float MeterHeight(SpaceShapingSession session, float half) =>
            Mathf.Min(Content(session).Top + MeterGap, half);

        public static void Measure(SpaceShapingSession session, out Vector3 centre, out float half)
        {
            Content(session).TryGet(out centre, out half);
            half += Padding;
        }

        private static BoundsBuilder Content(SpaceShapingSession session)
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

            return builder;
        }
    }
}
