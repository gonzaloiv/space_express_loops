using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    public static class SpaceShapingSessionExtensions
    {
        public static bool IsFixed(this SpaceShapingSession session, int index) =>
            session.Source(index).FixedMass;

        public static bool Pushes(this SpaceShapingSession session, int index) =>
            session.Source(index).Pushes;

        public static int IndexOf(this SpaceShapingSession session, Vector3 point)
        {
            for (int i = 0; i < session.SourceCount; i++)
            {
                if ((session.Source(i).Home - point).sqrMagnitude < 0.000001f)
                    return i;
            }

            return -1;
        }

        public static int ShipEndingAt(this SpaceShapingSession session, int sourceIndex)
        {
            for (int i = 0; i < session.ShipCount; i++)
            {
                ShipSpec ship = session.Ship(i);
                if (session.IndexOf(ship.Origin) == sourceIndex
                    || session.IndexOf(ship.Destination) == sourceIndex)
                    return i;
            }

            return -1;
        }

        public static int EndpointSource(this SpaceShapingSession session, Vector3 point)
        {
            int source = session.IndexOf(point);
            return source >= 0 && session.ShipEndingAt(source) >= 0 ? source : -1;
        }

        public static float RadiusAt(this SpaceShapingSession session, Vector3 point)
        {
            int index = session.IndexOf(point);
            return index >= 0 ? session.GetScale(index) * 0.5f : 0f;
        }

        // How far a ship's run passes from being caught: 0 once it reaches the destination's surface
        // (or its capture radius, if wider), otherwise its closest approach beyond it (field metres).
        public static float MissGap(this SpaceShapingSession session, int ship, TrajectoryResult result)
        {
            ShipSpec spec = session.Ship(ship);
            float catchRadius = Mathf.Max(spec.CaptureRadius, session.RadiusAt(spec.Destination));
            return Mathf.Max(result.ClosestApproach(spec.Destination) - catchRadius, 0f);
        }
    }
}
