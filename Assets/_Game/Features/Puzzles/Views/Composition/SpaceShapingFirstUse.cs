using System;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // The player's use of the cube, for the prompts: every pinch that changed the scale, and the first
    // completed move.
    internal sealed class SpaceShapingFirstUse
    {
        private const float ScaleEpsilon = 0.001f;

        private bool cubeMoved;
        private float scaleAtBegin;

        public event Action PinchCommitted;

        public event Action CubeMoved;

        public void Reset()
        {
            cubeMoved = false;
            scaleAtBegin = 0f;
        }

        public void ScalingStarted(float scale) => scaleAtBegin = scale;

        public void ScalingEnded(float scale)
        {
            if (Mathf.Abs(scale - scaleAtBegin) > ScaleEpsilon)
                PinchCommitted?.Invoke();
        }

        public void Moved()
        {
            if (cubeMoved)
                return;

            cubeMoved = true;
            CubeMoved?.Invoke();
        }
    }
}