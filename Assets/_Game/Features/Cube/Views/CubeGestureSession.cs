using Oculus.Interaction;
using UnityEngine;
using DigitalLove.Game.Spatial;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    // One grab's gesture: one hand moves the frame, two hands scale the universe (CubeScaleGesture) or
    // resize the frame depending on where they pinched. The listener owns the input plumbing.
    internal sealed class CubeGestureSession
    {
        private readonly CubeView zone;
        private readonly Grabbable grabbable;
        private readonly CubeFeedback feedback;
        private readonly CubeGestureSettings settings;
        private readonly CubeScaleGesture scale;

        private bool classified;
        private bool frameGrab;
        private bool moveGrab;
        private bool hadTwoHands;
        private bool moveStarted;
        private bool moveLocked;
        private int lastCount;
        private float startHandDistance;
        private Vector3 startSize;
        private Vector3 grabOffset;
        private Vector3 grabOrigin;

        public CubeGestureSession(
            CubeView zone, Grabbable grabbable, CubeFeedback feedback, CubeGestureSettings settings,
            CubeScaleSettings scaleSettings)
        {
            this.zone = zone;
            this.grabbable = grabbable;
            this.feedback = feedback;
            this.settings = settings;
            scale = new CubeScaleGesture(scaleSettings);
        }

        public bool Moved { get; private set; }

        public bool Scaled { get; private set; }

        public bool FrameGrab => frameGrab;

        // One hand holds the cube from inside its frame. The grab volume's margin is for two-hand
        // scaling only; a single pinch outside the frame neither moves nor refuses, and neither does
        // the hand left pinching after a two-hand scale.
        public bool MoveGrab => moveGrab;

        // A two-hand scale is under way, its short release delay included.
        public bool IsScaling => scale.Active;

        // Two hands drive the cube: resizing its frame, or scaling until they let go.
        public bool TwoHandGrab => frameGrab || scale.Active;

        // The hands that drive the cube: a hand that joins a move under way rides along, it does not
        // turn the move into a scale. A scale keeps its two hands until it commits.
        public int ActiveHands(int count)
        {
            if (scale.Active)
                return 2;

            return moveLocked ? 1 : count;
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
            moveGrab = false;
            hadTwoHands = false;
            moveStarted = false;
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
            grabOffset = zone.Centre - HandLocal();
            grabOrigin = HandLocal();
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
            if (scale.Active)
                return;

            if (moveStarted)
            {
                moveLocked = true;
                return;
            }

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
            if (moveLocked)
            {
                // The hand left holding may be the one that joined: carry on from where the cube is.
                grabOffset = zone.Centre - HandLocal();
                return;
            }

            moveGrab = !hadTwoHands && CubeGesture.HandInsideFrame(zone, grabbable);
            moveStarted = false;
            grabOrigin = HandLocal();
        }

        private void Apply(int count, float deltaSecs)
        {
            if (scale.Active)
                ScaleUniverse(count, deltaSecs);
            else if (count == 1 || moveLocked)
                Move();
            else if (frameGrab)
                ResizeFrame();

            zone.SetScaling(scale.Active);
        }

        private void ScaleUniverse(int count, float deltaSecs)
        {
            Scaled = true;
            CubeScaleHands hands = new(
                count, CubeGesture.PinchCentreWithinReach(zone, grabbable),
                CubeGesture.HandDistance(grabbable));
            scale.Tick(hands, feedback.MinScale, feedback.MaxScale, deltaSecs);
            zone.SetScale(scale.Scale);
        }

        private void Move()
        {
            if (!moveGrab)
                return;

            if (!zone.CanMove)
            {
                if ((HandLocal() - grabOrigin).sqrMagnitude
                    > settings.MoveRefuseDistance * settings.MoveRefuseDistance)
                    feedback.Refuse(ZoneRefusal.Locked);
                return;
            }

            if (!TryStartMove())
                return;

            Vector3 centre = zone.ConstrainMove(HandLocal() + grabOffset);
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

        // A move starts once the hand has travelled past the dead zone, so a pinch that wobbles in place
        // does not nudge the cube; the offset is taken then, so the cube does not jump.
        private bool TryStartMove()
        {
            if (moveStarted)
                return true;

            float deadZone = settings.MoveDeadZone;
            if ((HandLocal() - grabOrigin).sqrMagnitude < deadZone * deadZone)
                return false;

            moveStarted = true;
            grabOffset = zone.Centre - HandLocal();
            return true;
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

        private Vector3 HandLocal() => CubeGesture.HandLocal(zone, grabbable);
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
