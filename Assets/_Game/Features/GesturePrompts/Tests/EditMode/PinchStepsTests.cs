using NUnit.Framework;

namespace DigitalLove.Game.GesturePrompts.Tests
{
    public class PinchStepsTests
    {
        private const float Delay = PinchSteps.HoldSecs;

        [Test]
        public void PinchThenMissingPath_HoldsOnlyAfterTheDelay()
        {
            PinchSteps steps = new();

            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Update(false, false, 0f));
            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Update(false, false, 0.14f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, false, Delay));
        }

        [Test]
        public void PathArrives_LetGoAfterTheDelay()
        {
            PinchSteps steps = new();
            steps.Update(false, false, 0f);
            steps.Update(false, false, Delay);

            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(true, false, 2f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(true, false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(true, false, 2.16f));
        }

        [Test]
        public void LosingThePath_ReturnsToHold()
        {
            PinchSteps steps = new();
            steps.Update(true, false, 0f);
            steps.Update(true, false, Delay);

            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(false, false, 2f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(false, false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, false, 2.16f));
        }

        [Test]
        public void AFlickerShorterThanTheDelay_ChangesNothing()
        {
            PinchSteps steps = new();
            steps.Update(false, false, 0f);
            steps.Update(false, false, Delay);

            steps.Update(true, false, 2f);
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, false, 3f));
        }

        [Test]
        public void EarlyRelease_ReturnsToPinch()
        {
            PinchSteps steps = new();
            steps.Update(false, false, 0f);
            steps.Update(false, false, Delay);

            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(null, false, 2f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(null, false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Update(null, false, 2.16f));
        }

        [Test]
        public void GoodRelease_ClosesAfterTheDelay()
        {
            PinchSteps steps = new();
            steps.Update(true, false, 0f);
            steps.Update(true, false, Delay);

            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(null, true, 2f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(null, true, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Closed, steps.Update(null, true, 2.16f));
        }

        [Test]
        public void ReleaseRightAfterThePathArrives_StillCloses()
        {
            PinchSteps steps = new();
            steps.Update(false, false, 0f);
            steps.Update(false, false, Delay);

            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(true, false, 2f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(null, true, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Closed, steps.Update(null, true, 2.26f));
        }

        [Test]
        public void ReleaseRightAfterLosingThePath_ReturnsToPinch()
        {
            PinchSteps steps = new();
            steps.Update(true, false, 0f);
            steps.Update(true, false, Delay);

            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(false, false, 2f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(null, false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Update(null, false, 2.26f));
        }

        [Test]
        public void RepinchInsideTheDelay_KeepsLetGo()
        {
            PinchSteps steps = new();
            steps.Update(true, false, 0f);
            steps.Update(true, false, Delay);

            steps.Update(null, true, 2f);
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(true, false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(true, false, 3f));
        }

        [Test]
        public void Closed_StaysUntilReset()
        {
            PinchSteps steps = new();
            steps.Update(true, false, 0f);
            steps.Update(true, false, Delay);
            steps.Update(null, true, 2f);
            steps.Update(null, true, 2.16f);

            Assert.AreEqual(PinchSteps.Step.Closed, steps.Update(true, false, 5f));

            steps.Reset();
            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Current);
        }
    }
}
