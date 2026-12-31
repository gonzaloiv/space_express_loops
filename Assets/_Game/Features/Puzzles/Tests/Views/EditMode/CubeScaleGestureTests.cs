using DigitalLove.Game.SpaceShaping.Cube;
using NUnit.Framework;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class CubeScaleGestureTests
    {
        private const float Min = 0.6f;
        private const float Max = 1.8f;
        private const float Frame = 1f / 72f;
        private const float Release = 0.1f;
        private const float Start = 0.2f;
        private const float Together = 0.03f;
        private const float MinShrinkTravel = 0.075f;

        // Inside this gap the cube closes in slowly on purpose, to stay steady.
        private const float SteadyGap = 0.05f;

        private CubeScaleGesture gesture;
        private bool fromGrab;

        [SetUp]
        public void SetUp()
        {
            gesture = new CubeScaleGesture(new CubeScaleSettings
            {
                Travel = Start, HandsTogether = Together, MinShrinkTravel = MinShrinkTravel,
                FarSecs = 0.05f, NearSecs = 0.2f, ReleaseSecs = Release
            });
            fromGrab = true;
            gesture.Begin(1f);
            Hold(Start, Frame);
        }

        [Test]
        public void DriftingOut_FreezesTheScale_AndNeverEnds()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;

            Run(PinchHold.Pinching, false, Start * 3f, 20f);

            Assert.IsTrue(gesture.Active);
            Assert.AreEqual(held, gesture.Scale);
        }

        [Test]
        public void DriftingBack_CarriesOnFromTheFrozenScale_WithoutAJump()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;
            Run(PinchHold.Pinching, false, Start * 3f, 0.5f);

            Hold(Start * 2f, 0.5f);
            Assert.AreEqual(held, gesture.Scale, 1e-4f);

            Hold(Start * 1.8f, 1f);
            Assert.Less(gesture.Scale, held);
        }

        [Test]
        public void LettingGoOutside_EndsOnce_OnTheFrozenScale()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;
            Run(PinchHold.Pinching, false, Start * 3f, 0.5f);

            Run(PinchHold.Open, false, 0f, Release + Frame * 2f);

            Assert.IsFalse(gesture.Active);
            Assert.AreEqual(held, gesture.Scale);
        }

        [Test]
        public void EndingWhileHeld_StaysEnded()
        {
            gesture.End();

            Hold(Start * 1.5f, 0.5f);

            Assert.IsFalse(gesture.Active);
            Assert.AreEqual(1f, gesture.Scale);
        }

        [Test]
        public void ABlinkShorterThanTheDelay_CarriesOnTheSameEdit()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;

            Run(PinchHold.Open, true, 0f, Release * 0.5f);
            Assert.IsTrue(gesture.Active);
            Assert.AreEqual(held, gesture.Scale);

            Hold(Start * 1.3f, 0.2f);
            Run(PinchHold.Open, true, 0f, Release * 0.5f);
            Assert.IsTrue(gesture.Active);
            Assert.AreEqual(held, gesture.Scale, 1e-4f);
        }

        [Test]
        public void ARealRelease_EndsAfterTheDelay()
        {
            Run(PinchHold.Open, true, 0f, Release + Frame * 2f);

            Assert.IsFalse(gesture.Active);
        }

        [Test]
        public void ALostHand_NeverCommits_AndCarriesOnWhenItComesBack()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;

            Run(PinchHold.Lost, false, 0f, 5f);
            Assert.IsTrue(gesture.Active);
            Assert.AreEqual(held, gesture.Scale);

            fromGrab = false;
            Hold(Start * 1.5f, 0.2f);
            Assert.AreEqual(held, gesture.Scale, 1e-4f);
            Hold(Start * 1.7f, 1f);
            Assert.Greater(gesture.Scale, held);
        }

        [Test]
        public void GrabToBareHands_WithNoFrameBetween_DoesNotJump()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;

            fromGrab = false;
            Hold(Start * 1.4f, 0.5f);

            Assert.AreEqual(held, gesture.Scale, 1e-4f);
        }

        [Test]
        public void ALostHandThatComesBackOpen_IsARelease()
        {
            Run(PinchHold.Lost, false, 0f, 1f);
            Run(PinchHold.Open, false, 0f, Release + Frame * 2f);

            Assert.IsFalse(gesture.Active);
        }

        [TestCase(PinchHold.Pinching, PinchHold.Pinching, PinchHold.Pinching)]
        [TestCase(PinchHold.Pinching, PinchHold.Lost, PinchHold.Lost)]
        [TestCase(PinchHold.Lost, PinchHold.Open, PinchHold.Open)]
        [TestCase(PinchHold.Open, PinchHold.Pinching, PinchHold.Open)]
        public void TwoHands_AsOne(PinchHold first, PinchHold second, PinchHold expected)
        {
            Assert.AreEqual(expected, first.With(second));
            Assert.AreEqual(expected, second.With(first));
        }

        [Test]
        public void FarFromTheHands_TheCubeCoversMoreOfTheGap()
        {
            float far = GapCovered(1.6f);
            SetUp();
            float near = GapCovered(1.02f);

            Assert.Greater(far, near * 1.5f);
        }

        [Test]
        public void TheCube_CatchesUpWithinAQuarterSecond()
        {
            Hold(Start * 1.5f, 0.25f);

            Assert.AreEqual(1.5f, gesture.Scale, SteadyGap);
        }

        [TestCase(0.05f)]
        [TestCase(0.3f)]
        public void TheSameHandTravel_ChangesTheScaleTheSame_FromAnyGap(float gap)
        {
            gesture.Begin(1f);
            Hold(gap, Frame);

            Hold(gap + Start * 0.5f, 2f);

            Assert.AreEqual(1.5f, gesture.Scale, 0.001f);
        }

        [Test]
        public void ClosingTheHands_ShrinksByTheSameTravel()
        {
            Hold(Start * 0.75f, 2f);

            Assert.AreEqual(0.75f, gesture.Scale, 0.001f);
        }

        [TestCase(0.07f)]
        [TestCase(0.09f)]
        public void HandsThatStartClose_ReachTheMinimumBeforeTheyTouch(float gap)
        {
            gesture.Begin(1f);
            Hold(gap, Frame);

            Hold(Together, 3f);

            Assert.AreEqual(Min, gesture.Scale, 0.001f);
        }

        [Test]
        public void HandsThatStartAlmostTouching_ShrinkNoCoarserThanTheFloor()
        {
            gesture.Begin(1f);
            Hold(Together + 0.01f, Frame);

            Hold(Together, 3f);

            Assert.AreEqual(1f - 0.01f / MinShrinkTravel, gesture.Scale, 0.001f);
        }

        [Test]
        public void ATremblingHand_StaysAtTheSteadyFollow()
        {
            float still = GapCovered(1.01f);
            SetUp();
            float trembling = GapCovered(1.04f);

            Assert.AreEqual(still, trembling, 0.001f);
        }

        private float GapCovered(float ratio)
        {
            Hold(Start * ratio, Frame);
            return (gesture.Scale - 1f) / (ratio - 1f);
        }

        private void Hold(float distance, float secs) => Run(PinchHold.Pinching, true, distance, secs);

        private void Run(PinchHold hold, bool withinReach, float distance, float secs)
        {
            for (float t = 0f; t < secs - Frame * 0.5f; t += Frame)
                gesture.Tick(new CubeScaleHands(hold, fromGrab, withinReach, distance), Min, Max, Frame);
        }
    }
}
