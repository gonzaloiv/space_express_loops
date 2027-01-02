using System;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    // The two-hand scale from pinch to release. It ends only when the hands let go: while the hands
    // are away from the cube, or not tracked, the scale freezes, and a pinch that opens for less than the
    // release time carries on as the same edit.
    public sealed class CubeScaleGesture
    {
        // The gap between the hands' scale and the cube's: up to NearGap the cube follows at its
        // steadiest, so a hand's tremble stays out of it; from FarGap on, at full speed.
        private const float NearGap = 0.05f;
        private const float FarGap = 0.15f;

        private readonly CubeScaleSettings settings;

        private float startScale;
        private float startDistance;
        private float shrinkTravel;
        private float openSecs;
        private bool rebase;
        private bool fromGrab;

        public CubeScaleGesture(CubeScaleSettings settings)
        {
            this.settings = settings;
        }

        public bool Active { get; private set; }

        public float Scale { get; private set; }

        public void Begin(float scale)
        {
            Active = true;
            Scale = scale;
            openSecs = 0f;
            rebase = true;
        }

        public void End() => Active = false;

        public void Tick(in CubeScaleHands hands, float min, float max, float deltaSecs)
        {
            if (!Active)
                return;

            if (hands.Hold == PinchHold.Open)
            {
                Open(deltaSecs);
                return;
            }

            openSecs = 0f;
            // The grab and the bare hands measure from slightly different points: start over on a switch.
            rebase |= hands.FromGrab != fromGrab;
            fromGrab = hands.FromGrab;
            if (hands.Hold == PinchHold.Pinching && hands.WithinReach)
                Follow(hands.Distance, min, max, deltaSecs);
            else
                rebase = true;
        }

        // The scale holds where the last two-hand frame left it, so opening the fingers changes nothing.
        private void Open(float deltaSecs)
        {
            rebase = true;
            openSecs += deltaSecs;
            if (openSecs >= settings.ReleaseSecs)
                Active = false;
        }

        private void Follow(float distance, float min, float max, float deltaSecs)
        {
            if (distance < 0.0001f)
                return;

            if (rebase)
            {
                rebase = false;
                startScale = Scale;
                startDistance = distance;
                shrinkTravel = ShrinkTravel(min);
            }

            float moved = distance - startDistance;
            float travel = moved < 0f ? shrinkTravel : settings.Travel;
            float target = CubeGesture.ScaleTarget(startScale, moved, travel, min, max);
            float secs = FollowSecs(Mathf.Abs(target - Scale));
            Scale = Mathf.Lerp(Scale, target, 1f - Mathf.Exp(-deltaSecs / Mathf.Max(secs, 0.001f)));
        }

        // Hands can always open further, but they close only until they touch. When the gap at the pinch
        // is too short for the full travel, shrinking uses what there is to reach the minimum.
        private float ShrinkTravel(float min)
        {
            float room = startDistance - settings.HandsTogether;
            float fitted = room / Mathf.Max(startScale - min, 0.001f);
            return Mathf.Min(settings.Travel, Mathf.Max(fitted, settings.MinShrinkTravel));
        }

        // Far from the hands the cube catches up fast; close to them it stays steady.
        private float FollowSecs(float gap) =>
            Mathf.Lerp(settings.NearSecs, settings.FarSecs, Mathf.InverseLerp(NearGap, FarGap, gap));
    }

    public readonly struct CubeScaleHands
    {
        public readonly PinchHold Hold;
        // Measured by the SDK's grab, or read from the hands after it dropped one.
        public readonly bool FromGrab;
        public readonly bool WithinReach;
        public readonly float Distance;

        public CubeScaleHands(PinchHold hold, bool fromGrab, bool withinReach, float distance)
        {
            Hold = hold;
            FromGrab = fromGrab;
            WithinReach = withinReach;
            Distance = distance;
        }
    }

    [Serializable]
    public struct CubeScaleSettings
    {
        [Tooltip("How far the hands move apart, in metres, to add 1 to the scale: higher is finer. The same for every cube size. Shrinking uses it too when the hands have room to close.")]
        [Min(0.01f)] public float Travel;
        [Tooltip("The gap between two pinches that touch, in metres: shrinking reaches the minimum by here.")]
        [Min(0f)] public float HandsTogether;
        [Tooltip("The shortest travel shrinking may use, in metres per 1 of scale: higher keeps small cubes finer.")]
        [Min(0.01f)] public float MinShrinkTravel;
        [Tooltip("Follow time while the cube is far from the hands' scale: lower catches up faster.")]
        [Min(0.001f)] public float FarSecs;
        [Tooltip("Follow time close to the hands' scale: higher is steadier.")]
        [Min(0.001f)] public float NearSecs;
        [Tooltip("How long the pinch must stay open before a scale commits or a move ends. A shorter gap in the hand tracking does not break the gesture.")]
        [Min(0f)] public float ReleaseSecs;
    }
}
