using System;
using System.Collections.Generic;
using DigitalLove.Global;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using UnityEngine;
using DigitalLove.Game.Spatial;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    public class CubeGrabListener : MonoBehaviour
    {
        [SerializeField] private Grabbable grabbable;
        [SerializeField] private HandGrabInteractable interactable;
        [SerializeField] private CubeView zone;
        [SerializeField] private Renderer frameRenderer;
        [SerializeField] private Renderer fillRenderer;

        [Header("Palette")]
        [SerializeField] private ColorValue neutral;
        [SerializeField] private ColorValue accent;
        [SerializeField] private ColorValue success;
        [SerializeField] private ColorValue danger;

        [Header("Frame - the region")]
        [SerializeField] private float frameGain = 1.5f;
        [SerializeField] private float frameGrowRatio = 2f;

        [Header("Frame - corner brackets (share of an edge; 0.5 lights it all)")]
        [SerializeField, Range(0f, 0.6f)] private float bracketIdle = 0.16f;
        [SerializeField, Range(0f, 0.6f)] private float bracketHover = 0.3f;
        [Tooltip("Where a one-hand pinch would pick the cube up (inside a movable cube's frame).")]
        [SerializeField, Range(0f, 0.6f)] private float bracketMove = 0.45f;
        [SerializeField, Range(0f, 0.6f)] private float bracketActive = 0.6f;
        [SerializeField, Min(0f)] private float bracketSecs = 0.15f;
        [Tooltip("A cube that cannot move: how far its brackets reach at rest (0.5+ is the whole frame) and its outline's alpha.")]
        [SerializeField, Range(0f, 0.6f)] private float bracketFixed = 0.6f;
        [SerializeField, Range(0f, 1f)] private float fixedFrameAlpha = 0.45f;

        [Header("Fill - the scaled space")]
        [SerializeField] private float fillIdleAlpha = 0.1f;
        [Tooltip("Fill alpha while a hand hovers where a pinch would move the cube.")]
        [SerializeField] private float fillMoveAlpha = 0.22f;
        [SerializeField] private float fillActiveAlpha = 0.45f;

        [Header("Scale")]
        [SerializeField] private CubeScaleSettings scaling = new()
        {
            Travel = 0.1875f, HandsTogether = 0.03f, MinShrinkTravel = 0.075f,
            FarSecs = 0.05f, NearSecs = 0.2f, ReleaseSecs = 0.3f
        };
        [SerializeField] private float moveRefuseDistance = 0.02f;
        [Tooltip("How far a one-hand pinch travels before the cube starts to follow it.")]
        [SerializeField, Min(0f)] private float moveDeadZone = 0.015f;
        [SerializeField] private float resizeRefuseRatio = 0.03f;

        [Header("Refuse")]
        [SerializeField] private float refuseSecs = 0.18f;

        private CubeFeedback feedback;
        private CubeGestureSession gesture;
        private bool locked;

        private readonly CubeHoverTracker hover = new();
        private readonly List<HandGrabInteractor> releasing = new();

        public event Action<ZoneRefusal> Refused
        {
            add => feedback.Refused += value;
            remove => feedback.Refused -= value;
        }

        public event Action<int> OutOfBoundsAt
        {
            add => feedback.OutOfBoundsAt += value;
            remove => feedback.OutOfBoundsAt -= value;
        }

        public event Action MoveCompleted;

        public event Action MoveEnded;

        public CubeMoveRefusal MoveRefusal => feedback.MoveRefusal;

        public Color Danger => feedback.Danger;

        // A hand is grabbing the cube (a move or a scale in progress, its release delay included).
        public bool IsHeld => !locked && (grabbable.SelectingPointsCount > 0 || gesture.IsHeld);

        private bool moving;

        private void Awake()
        {
            feedback = new CubeFeedback(frameRenderer, fillRenderer, BuildPalette());
            gesture = new CubeGestureSession(
                zone, grabbable, feedback, BuildGestureSettings(), scaling, new CubeHeldHands(interactable));
        }

        private void OnEnable() => grabbable.WhenPointerEventRaised += OnPointerEvent;

        private void OnDisable()
        {
            grabbable.WhenPointerEventRaised -= OnPointerEvent;
            DropGesture();
        }

        public void SetLocked(bool value)
        {
            locked = value;
            if (!locked)
                return;

            EndGesture();
            ReleaseHands();
        }

        // Hiding a cube while a hand holds it cancels the grab mid-select, and the hands never hover
        // that cube again. Every hide and every lock lets go first, so the hands unselect cleanly
        // while the cube is still active.
        public void ReleaseHands()
        {
            releasing.Clear();
            foreach (HandGrabInteractor hand in interactable.SelectingInteractors)
                releasing.Add(hand);
            for (int i = 0; i < releasing.Count; i++)
                releasing[i].Unselect();
            releasing.Clear();
        }

        // Ends the gesture without completing it, when the cube is placed again or hidden under the hands.
        public void DropGesture()
        {
            gesture.End();
            SnapGrabVolumeHome();
        }

        public void ClearMoveRefusal() => feedback.ClearMoveRefusal();

        public void SetScaleEnvelope(float min, float max) => feedback.SetScaleEnvelope(min, max);

        public void SetDormant(bool value) => feedback.SetDormant(value);

        public void SetPrediction(ZoneVerdict verdict) => feedback.SetPrediction(verdict);

        public void ClearPrediction() => feedback.ClearPrediction();

        public void Refuse(ZoneRefusal reason) => feedback.Refuse(reason);

        private void OnPointerEvent(PointerEvent evt) => hover.Track(evt);

        private void Update()
        {
            if (locked)
            {
                // A pinch held through the lock can select again; a locked cube stays unheld.
                if (grabbable.SelectingPointsCount > 0)
                    ReleaseHands();
                return;
            }

            int count = grabbable.SelectingPointsCount;
            if (count == 0 && !gesture.IsHeld)
            {
                EndGesture();
                return;
            }

            // The SDK dropped the cube mid-gesture: keep the grab volume where a new pinch can find it.
            if (count == 0)
                SnapGrabVolumeHome();
            gesture.Tick(count, Time.deltaTime);
            int hands = gesture.ActiveHands(count);
            bool stray = hands == 1 ? !gesture.MoveGrab : !gesture.TwoHandGrab;
            SetMoving(hands == 1 && zone.CanMove && !stray);
            ApplyFeedback(stray ? 0 : hands);
        }

        private void SetMoving(bool value)
        {
            if (moving == value)
                return;

            moving = value;
            if (value)
                return;

            feedback.ClearMoveRefusal();
            MoveEnded?.Invoke();
        }

        private void EndGesture()
        {
            bool moved = gesture.Moved;
            bool scaled = gesture.Scaled;
            SetMoving(false);
            if (moved)
                MoveCompleted?.Invoke();

            if (moved && !scaled)
                zone.ResetScale();

            DropGesture();
            ApplyFeedback(0);
        }

        // The Grabbable's default transformer drags and scales this grab volume with the hands; put it
        // back on the cube so the next pinch finds it.
        private void SnapGrabVolumeHome()
        {
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = Vector3.one;
        }

        private void ApplyFeedback(int count) =>
            feedback.Apply(zone, count, gesture.FrameGrab, hover.Kind(zone));

        private CubePalette BuildPalette() =>
            new()
            {
                Neutral = neutral.value,
                Accent = accent.value,
                Success = success.value,
                Danger = danger.value,
                FillIdleAlpha = fillIdleAlpha,
                FillMoveAlpha = fillMoveAlpha,
                FillActiveAlpha = fillActiveAlpha,
                RefuseSecs = refuseSecs,
                BracketIdle = bracketIdle,
                BracketHover = bracketHover,
                BracketMove = bracketMove,
                BracketActive = bracketActive,
                BracketSecs = bracketSecs,
                BracketFixed = bracketFixed,
                FixedFrameAlpha = fixedFrameAlpha
            };

        private CubeGestureSettings BuildGestureSettings() =>
            new()
            {
                MoveRefuseDistance = moveRefuseDistance,
                MoveDeadZone = moveDeadZone,
                ResizeRefuseRatio = resizeRefuseRatio,
                FrameGain = frameGain,
                FrameGrowRatio = frameGrowRatio
            };
    }
}
