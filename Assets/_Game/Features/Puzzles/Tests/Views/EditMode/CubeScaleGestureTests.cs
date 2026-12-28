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

        // Inside this gap the cube closes in slowly on purpose, to stay steady.
        private const float SteadyGap = 0.05f;

        private CubeScaleGesture gesture;

        [SetUp]
        public void SetUp()
        {
            gesture = new CubeScaleGesture(new CubeScaleSettings
                { Gain = 1f, FarSecs = 0.05f, NearSecs = 0.2f, ReleaseSecs = Release });
            gesture.Begin(1f);
            Hold(Start, Frame);
        }

        [Test]
        public void DriftingOut_FreezesTheScale_AndNeverEnds()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;

            Run(2, false, Start * 3f, 20f);

            Assert.IsTrue(gesture.Active);
            Assert.AreEqual(held, gesture.Scale);
        }

        [Test]
        public void DriftingBack_CarriesOnFromTheFrozenScale_WithoutAJump()
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;
            Run(2, false, Start * 3f, 0.5f);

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
            Run(2, false, Start * 3f, 0.5f);

            Run(0, false, 0f, Release + Frame * 2f);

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

        [TestCase(0)]
        [TestCase(1)]
        public void ABlinkShorterThanTheDelay_CarriesOnTheSameEdit(int handsLeft)
        {
            Hold(Start * 1.3f, 1f);
            float held = gesture.Scale;

            Run(handsLeft, true, 0f, Release * 0.5f);
            Assert.IsTrue(gesture.Active);
            Assert.AreEqual(held, gesture.Scale);

            Hold(Start * 1.3f, 0.2f);
            Run(handsLeft, true, 0f, Release * 0.5f);
            Assert.IsTrue(gesture.Active);
            Assert.AreEqual(held, gesture.Scale, 1e-4f);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ARealRelease_EndsAfterTheDelay(int handsLeft)
        {
            Run(handsLeft, true, 0f, Release + Frame * 2f);

            Assert.IsFalse(gesture.Active);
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

        private void Hold(float distance, float secs) => Run(2, true, distance, secs);

        private void Run(int hands, bool withinReach, float distance, float secs)
        {
            for (float t = 0f; t < secs - Frame * 0.5f; t += Frame)
                gesture.Tick(new CubeScaleHands(hands, withinReach, distance), Min, Max, Frame);
        }
    }
}
