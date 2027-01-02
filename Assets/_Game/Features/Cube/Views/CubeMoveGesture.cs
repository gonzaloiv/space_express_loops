using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    // The one-hand move from pinch to release, with the scale's rules: it ends only when the fingers
    // stay open for the release time. A hand that is not tracked pauses it, and a pinch that flickers
    // carries on from where the cube is.
    public sealed class CubeMoveGesture
    {
        private readonly float deadZone;
        private readonly float releaseSecs;

        private Vector3 origin;
        private Vector3 offset;
        private float openSecs;
        private bool rebase;
        private bool fromGrab;

        public CubeMoveGesture(float deadZone, float releaseSecs)
        {
            this.deadZone = deadZone;
            this.releaseSecs = releaseSecs;
        }

        public bool Active { get; private set; }

        // The hand has travelled past the dead zone, so the cube follows it.
        public bool Started { get; private set; }

        public void Begin(Vector3 hand)
        {
            Active = true;
            Started = false;
            origin = hand;
            openSecs = 0f;
            rebase = false;
            fromGrab = true;
        }

        public void End()
        {
            Active = false;
            Started = false;
        }

        // Another hand or another reading of it: carry on from where the cube is.
        public void Rebase() => rebase = true;

        public bool HasTravelled(Vector3 hand, float distance) =>
            (hand - origin).sqrMagnitude >= distance * distance;

        // True when the cube should follow, with the centre the hand asks for.
        public bool Tick(in CubeMoveHand hand, Vector3 centre, float deltaSecs, out Vector3 target)
        {
            target = centre;
            if (!Active || !Follows(hand, deltaSecs))
                return false;

            if (rebase)
            {
                rebase = false;
                offset = centre - hand.Position;
                if (!Started)
                    origin = hand.Position;
            }

            if (!Started && !TryStart(hand.Position, centre))
                return false;

            target = hand.Position + offset;
            return true;
        }

        private bool Follows(in CubeMoveHand hand, float deltaSecs)
        {
            if (hand.Hold == PinchHold.Pinching)
            {
                openSecs = 0f;
                // The grab and the bare hand measure from slightly different points.
                rebase |= hand.FromGrab != fromGrab;
                fromGrab = hand.FromGrab;
                return true;
            }

            rebase = true;
            openSecs = hand.Hold == PinchHold.Open ? openSecs + deltaSecs : 0f;
            if (openSecs >= releaseSecs)
                Active = false;
            return false;
        }

        // A pinch that wobbles in place does not nudge the cube; the offset is taken once the hand has
        // left the dead zone, so the cube does not jump.
        private bool TryStart(Vector3 hand, Vector3 centre)
        {
            if (!HasTravelled(hand, deadZone))
                return false;

            Started = true;
            offset = centre - hand;
            return true;
        }
    }

    public readonly struct CubeMoveHand
    {
        public readonly PinchHold Hold;
        // Measured by the SDK's grab, or read from the hand after it dropped the cube.
        public readonly bool FromGrab;
        public readonly Vector3 Position;

        public CubeMoveHand(PinchHold hold, bool fromGrab, Vector3 position)
        {
            Hold = hold;
            FromGrab = fromGrab;
            Position = position;
        }
    }
}
