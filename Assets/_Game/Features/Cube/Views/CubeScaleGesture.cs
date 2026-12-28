using System;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    // The two-hand scale from pinch to release. It ends only when the hands let go: while the hands
    // are away from the cube the scale freezes, and a pinch that opens for less than the release time
    // carries on as the same edit.
    public sealed class CubeScaleGesture
    {
        // The gap between the hands' scale and the cube's: up to NearGap the cube follows at its
        // steadiest, so a hand's tremble stays out of it; from FarGap on, at full speed.
        private const float NearGap = 0.05f;
        private const float FarGap = 0.15f;

        private readonly CubeScaleSettings settings;

        private float startScale;
        private float startDistance;
        private float openSecs;
        private bool rebase;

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

            if (hands.Count < 2)
            {
                Open(deltaSecs);
                return;
            }

            openSecs = 0f;
            if (hands.WithinReach)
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
            }

            float target = CubeGesture.ScaleTarget(
                startScale, distance / startDistance, settings.Gain, min, max);
            float secs = FollowSecs(Mathf.Abs(target - Scale));
            Scale = Mathf.Lerp(Scale, target, 1f - Mathf.Exp(-deltaSecs / Mathf.Max(secs, 0.001f)));
        }

        // Far from the hands the cube catches up fast; close to them it stays steady.
        private float FollowSecs(float gap) =>
            Mathf.Lerp(settings.NearSecs, settings.FarSecs, Mathf.InverseLerp(NearGap, FarGap, gap));
    }

    public readonly struct CubeScaleHands
    {
        public readonly int Count;
        public readonly bool WithinReach;
        public readonly float Distance;

        public CubeScaleHands(int count, bool withinReach, float distance)
        {
            Count = count;
            WithinReach = withinReach;
            Distance = distance;
        }
    }

    [Serializable]
    public struct CubeScaleSettings
    {
        public float Gain;
        [Tooltip("Follow time while the cube is far from the hands' scale: lower catches up faster.")]
        [Min(0.001f)] public float FarSecs;
        [Tooltip("Follow time close to the hands' scale: higher is steadier.")]
        [Min(0.001f)] public float NearSecs;
        [Tooltip("How long the pinch must stay open before the edit commits.")]
        [Min(0f)] public float ReleaseSecs;
    }
}
