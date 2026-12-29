using Oculus.Interaction;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    public static class CubeGesture
    {
        public static bool HandInsideScale(CubeView zone, Grabbable grabbable) =>
            zone.ScaleContains(HandWorld(zone, grabbable));

        public static bool HandInsideFrame(CubeView zone, Grabbable grabbable) =>
            zone.FrameContains(HandWorld(zone, grabbable));

        // Two hands straddle a small cube, so the test is the point between the pinches, not each hand.
        public static bool PinchCentreInsideScale(CubeView zone, Grabbable grabbable) =>
            zone.ScaleContains(PinchCentre(zone, grabbable));

        // Stretching with one hand carries the centre well off a small cube, so a scale under way
        // keeps following over a wider volume than the one it starts in.
        public static bool PinchCentreWithinReach(CubeView zone, Grabbable grabbable) =>
            zone.ScaleReaches(PinchCentre(zone, grabbable));

        private static Vector3 PinchCentre(CubeView zone, Grabbable grabbable)
        {
            if (grabbable.GrabPoints.Count < 2)
                return HandWorld(zone, grabbable);

            return (grabbable.GrabPoints[0].position + grabbable.GrabPoints[1].position) * 0.5f;
        }

        public static Vector3 HandWorld(CubeView zone, Grabbable grabbable) =>
            grabbable.GrabPoints.Count > 0 ? grabbable.GrabPoints[0].position : zone.transform.position;

        public static Vector3 HandLocal(CubeView zone, Grabbable grabbable) =>
            zone.ToLocal(HandWorld(zone, grabbable));

        public static float HandDistance(Grabbable grabbable)
        {
            if (grabbable.GrabPoints.Count < 2)
                return 0f;

            return Vector3.Distance(grabbable.GrabPoints[0].position, grabbable.GrabPoints[1].position);
        }

        // By how far the hands moved, not by the ratio of their gaps: a ratio turns coarse when the
        // hands start close together, which a small cube forces.
        public static float ScaleTarget(float startScale, float moved, float travel, float min, float max) =>
            Mathf.Clamp(startScale + moved / travel, min, max);

        public static float ResizeFactor(float ratio, float gain, float maxGrow) =>
            Mathf.Clamp(Mathf.Pow(ratio, gain), 1f, maxGrow);
    }
}
