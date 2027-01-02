using Oculus.Interaction;
using UnityEngine;
using DigitalLove.Game.Spatial;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    // One grab's gesture: one hand moves the frame (CubeMoveGesture), two hands scale the universe (CubeScaleGesture) or
    // resize the frame depending on where they pinched. The listener owns the input plumbing.
    internal sealed class CubeGestureSession
    {
        private readonly CubeView zone;
        private readonly Grabbable grabbable;
        private readonly CubeFeedback feedback;
        private readonly CubeGestureSettings settings;
        private readonly CubeScaleGesture scale;
        private readonly CubeMoveGesture move;
        private readonly CubeHeldHands held;

        private bool classified;
        private bool frameGrab;
        private bool hadTwoHands;
        private bool moveLocked;
        private int lastCount;
        private float startHandDistance;
        private Vector3 startSize;

        public CubeGestureSession(
            CubeView zone, Grabbable grabbable, CubeFeedback feedback, CubeGestureSettings settings,
            CubeScaleSettings scaleSettings, CubeHeldHands held)
        {
            this.zone = zone;
            this.grabbable = grabbable;
            this.feedback = feedback;
            this.settings = settings;
            this.held = held;
            scale = new CubeScaleGesture(scaleSettings);
            move = new CubeMoveGesture(settings.MoveDeadZone, scaleSettings.ReleaseSecs);
        }

        public bool Moved { get; private set; }

        public bool Scaled { get; private set; }

        public bool FrameGrab => frameGrab;

        // One hand holds the cube from inside its frame. The grab volume's margin is for two-hand
        // scaling only; a single pinch outside the frame neither moves nor refuses, and neither does
        // the hand left pinching after a two-hand scale.
        public bool MoveGrab => move.Active;

        // A scale or a move is under way, its short release delay and a lost hand included.
        public bool IsHeld => scale.Active || HoldsMove;

        private bool HoldsMove => move.Active && zone.CanMove;

        // Two hands drive the cube: resizing its frame, or scaling until they let go.
        public bool TwoHandGrab => frameGrab || scale.Active;

        // The hands that drive the cube: a hand that joins a move under way rides along, it does not
        // turn the move into a scale. A scale keeps its two hands until it commits.
        public int ActiveHands(int count)
        {
            if (scale.Active)
                return 2;

            return moveLocked || HoldsMove && count == 0 ? 1 : count;
        }

        public void Tick(int count, float deltaSecs)
        {
            if (!classified)
                Begin();

            TrackCount(count);
            Apply(count, deltaSecs);
            lastCount = count;
        }

        public void End()
        {
            Moved = false;
            Scaled = false;
            zone.SetScaling(false);
            scale.End();
            move.End();
            hadTwoHands = false;
            moveLocked = false;
            classified = false;
            lastCount = 0;
        }

        private void Begin()
        {
            classified = true;
            Moved = false;
            Scaled = false;
            frameGrab = !CubeGesture.HandInsideScale(zone, grabbable);
        }

        private void TrackCount(int count)
        {
            if (count >= 2 && lastCount < 2)
                SecondHandJoined();

            if (count == 1 && lastCount != 1)
                OneHandLeft();
        }

        // Once the cube is moving, the grab stays a move until every hand lets go: a second hand that
        // pinches near the cube mid-move does not start a scale.
        private void SecondHandJoined()
        {
            held.Capture();
            if (scale.Active)
                return;

            if (move.Started)
            {
                moveLocked = true;
                return;
            }

            move.End();
            startHandDistance = CubeGesture.HandDistance(grabbable);
            startSize = zone.Size;
            bool inside = CubeGesture.PinchCentreInsideScale(zone, grabbable);
            frameGrab = zone.CanResize && !inside;
            hadTwoHands = true;
            if (inside)
                scale.Begin(zone.Scale);
        }

        private void OneHandLeft()
        {
            // A scale keeps reading the two hands it started with.
            if (scale.Active)
                return;

            held.Capture();
            if (HoldsMove)
            {
                // The hand may be the one that joined, or the same one grabbing again.
                move.Rebase();
                return;
            }

            if (!hadTwoHands && CubeGesture.HandInsideFrame(zone, grabbable))
                move.Begin(CubeGesture.HandLocal(zone, grabbable));
        }

        private void Apply(int count, float deltaSecs)
        {
            if (scale.Active)
                ScaleUniverse(count, deltaSecs);
            else if (count <= 1 || moveLocked)
                Move(count, deltaSecs);
            else if (frameGrab)
                ResizeFrame();

            zone.SetScaling(scale.Active);
        }

        private void ScaleUniverse(int count, float deltaSecs)
        {
            Scaled = true;
            scale.Tick(
                held.Read(count, zone, grabbable), feedback.MinScale, feedback.MaxScale, deltaSecs);
            zone.SetScale(scale.Scale);
        }

        private void Move(int count, float deltaSecs)
        {
            if (!move.Active)
                return;

            CubeMoveHand hand = held.ReadOne(count, zone, grabbable);
            if (!zone.CanMove)
            {
                if (move.HasTravelled(hand.Position, settings.MoveRefuseDistance))
                    feedback.Refuse(ZoneRefusal.Locked);
                return;
            }

            if (move.Tick(hand, zone.Centre, deltaSecs, out Vector3 target))
                MoveFrame(zone.ConstrainMove(target));
        }

        private void MoveFrame(Vector3 centre)
        {
            ZonePlacement placement = zone.CanPlace(centre, zone.Size);
            if (placement.Blocked)
            {
                feedback.SetMoveRefusal(placement.Endpoint, centre, zone.Size);
                feedback.Refuse(ZoneRefusal.OutOfBounds, placement.Endpoint);
                return;
            }

            feedback.ClearMoveRefusal();
            zone.SetFrame(centre, zone.Size);
            Moved = true;
        }

        private void ResizeFrame()
        {
            if (startHandDistance < 0.0001f)
                return;

            float ratio = CubeGesture.HandDistance(grabbable) / startHandDistance;
            if (!zone.CanResize)
            {
                if (Mathf.Abs(ratio - 1f) > settings.ResizeRefuseRatio)
                    feedback.Refuse(ZoneRefusal.Locked);
                return;
            }

            Vector3 size = startSize * CubeGesture.ResizeFactor(
                ratio, settings.FrameGain, settings.FrameGrowRatio);
            if (zone.CanPlace(zone.Centre, size).Blocked)
            {
                feedback.Refuse(ZoneRefusal.OutOfBounds);
                return;
            }

            zone.SetFrame(zone.Centre, size);
        }
    }

    internal struct CubeGestureSettings
    {
        public float MoveRefuseDistance;
        public float MoveDeadZone;
        public float ResizeRefuseRatio;
        public float FrameGain;
        public float FrameGrowRatio;
    }
}
