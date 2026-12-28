using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    // The two hands of a scale. The SDK drops a hand that loses tracking, and takes it back only on a new
    // pinch made on the cube, so from then on the scale reads the hands themselves: a pinch that never
    // opened carries on.
    internal sealed class CubeHeldHands
    {
        private readonly HandGrabInteractable interactable;

        private HandGrabInteractor first;
        private HandGrabInteractor second;

        public CubeHeldHands(HandGrabInteractable interactable)
        {
            this.interactable = interactable;
        }

        // Call while both hands hold the cube.
        public void Capture()
        {
            first = null;
            second = null;
            foreach (HandGrabInteractor hand in interactable.SelectingInteractors)
            {
                if (first == null)
                    first = hand;
                else if (second == null)
                    second = hand;
            }
        }

        public CubeScaleHands Read(int count, CubeView zone, Grabbable grabbable)
        {
            if (count >= 2)
            {
                return new CubeScaleHands(
                    PinchHold.Pinching, true, CubeGesture.PinchCentreWithinReach(zone, grabbable),
                    CubeGesture.HandDistance(grabbable));
            }

            PinchHold hold = HoldOf(first).With(HoldOf(second));
            if (hold != PinchHold.Pinching)
                return new CubeScaleHands(hold, false, false, 0f);

            Vector3 one = first.HandGrabApi.GetPinchCenter();
            Vector3 other = second.HandGrabApi.GetPinchCenter();
            return new CubeScaleHands(
                hold, false, zone.ScaleReaches((one + other) * 0.5f), Vector3.Distance(one, other));
        }

        private PinchHold HoldOf(HandGrabInteractor hand)
        {
            if (hand == null)
                return PinchHold.Open;
            if (!hand.Hand.IsConnected)
                return PinchHold.Lost;

            return hand.HandGrabApi.IsHandPinchGrabbing(interactable.PinchGrabRules)
                ? PinchHold.Pinching
                : PinchHold.Open;
        }
    }
}
