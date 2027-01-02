using DigitalLove.Game.SpaceShaping.Cube;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class CubeMoveGestureTests
    {
        private const float Frame = 1f / 72f;
        private const float DeadZone = 0.015f;
        private const float Release = 0.3f;

        private CubeMoveGesture gesture;
        private Vector3 cube;

        [SetUp]
        public void SetUp()
        {
            gesture = new CubeMoveGesture(DeadZone, Release);
            cube = Vector3.zero;
            gesture.Begin(Vector3.zero);
            Pinch(0.02f);
            Pinch(0.1f);
        }

        [Test]
        public void TheCube_FollowsTheHand() => Assert.AreEqual(0.08f, cube.x, 1e-4f);

        [Test]
        public void AWobbleInTheDeadZone_DoesNotMoveTheCube()
        {
            gesture.Begin(Vector3.zero);
            float before = cube.x;

            Pinch(0.01f);

            Assert.IsFalse(gesture.Started);
            Assert.AreEqual(before, cube.x);
        }

        [Test]
        public void AFlickerShorterThanTheDelay_CarriesOn_WithoutAJump()
        {
            float before = cube.x;

            Run(PinchHold.Open, 0f, Release * 0.7f);
            Pinch(0.15f);
            Assert.AreEqual(before, cube.x, 1e-4f);

            Pinch(0.2f);
            Assert.AreEqual(before + 0.05f, cube.x, 1e-4f);
        }

        [Test]
        public void RepeatedFlickers_DoNotAddUpToARelease()
        {
            for (int i = 0; i < 5; i++)
            {
                Run(PinchHold.Open, 0f, Release * 0.7f);
                Pinch(0.1f);
            }

            Assert.IsTrue(gesture.Active);
        }

        [Test]
        public void ARealRelease_EndsAfterTheDelay_WhereTheCubeWas()
        {
            float before = cube.x;

            Run(PinchHold.Open, 0.5f, Release + Frame * 2f);

            Assert.IsFalse(gesture.Active);
            Assert.AreEqual(before, cube.x);
        }

        [Test]
        public void ALostHand_NeverEndsTheMove()
        {
            Run(PinchHold.Lost, 0f, 5f);

            Assert.IsTrue(gesture.Active);
        }

        [Test]
        public void GrabToBareHand_DoesNotJump()
        {
            float before = cube.x;

            Step(PinchHold.Pinching, false, 0.13f);
            Assert.AreEqual(before, cube.x, 1e-4f);

            Step(PinchHold.Pinching, false, 0.16f);
            Assert.AreEqual(before + 0.03f, cube.x, 1e-4f);
        }

        private void Pinch(float x) => Step(PinchHold.Pinching, true, x);

        private void Run(PinchHold hold, float x, float secs)
        {
            for (float t = 0f; t < secs - Frame * 0.5f; t += Frame)
                Step(hold, false, x);
        }

        private void Step(PinchHold hold, bool fromGrab, float x)
        {
            CubeMoveHand hand = new(hold, fromGrab, Vector3.right * x);
            if (gesture.Tick(hand, cube, Frame, out Vector3 target))
                cube = target;
        }
    }
}
