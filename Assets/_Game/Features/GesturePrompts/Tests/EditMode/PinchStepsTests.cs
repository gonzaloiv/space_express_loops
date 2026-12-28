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

            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Update(false, 0f));
            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Update(false, 0.14f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, Delay));
        }

        [Test]
        public void PathArrives_LetGoAfterTheDelay()
        {
            PinchSteps steps = new();
            steps.Update(false, 0f);
            steps.Update(false, Delay);

            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(true, 2f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(true, 2.1f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(true, 2.16f));
        }

        [Test]
        public void LosingThePath_ReturnsToHold()
        {
            PinchSteps steps = new();
            steps.Update(true, 0f);
            steps.Update(true, Delay);

            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(false, 2f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, 2.16f));
        }

        [Test]
        public void AFlickerShorterThanTheDelay_ChangesNothing()
        {
            PinchSteps steps = new();
            steps.Update(false, 0f);
            steps.Update(false, Delay);

            steps.Update(true, 2f);
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(false, 3f));
        }

        [Test]
        public void EarlyRelease_ReturnsToPinch()
        {
            PinchSteps steps = new();
            steps.Update(false, 0f);
            steps.Update(false, Delay);

            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(null, 2f));
            Assert.AreEqual(PinchSteps.Step.Hold, steps.Update(null, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Update(null, 2.16f));
        }

        [Test]
        public void GoodRelease_ClosesAfterTheDelay()
        {
            PinchSteps steps = new();
            steps.Update(true, 0f);
            steps.Update(true, Delay);

            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(null, 2f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(null, 2.1f));
            Assert.AreEqual(PinchSteps.Step.Closed, steps.Update(null, 2.16f));
        }

        [Test]
        public void RepinchInsideTheDelay_KeepsLetGo()
        {
            PinchSteps steps = new();
            steps.Update(true, 0f);
            steps.Update(true, Delay);

            steps.Update(null, 2f);
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(true, 2.1f));
            Assert.AreEqual(PinchSteps.Step.LetGo, steps.Update(true, 3f));
        }

        [Test]
        public void Closed_StaysUntilReset()
        {
            PinchSteps steps = new();
            steps.Update(true, 0f);
            steps.Update(true, Delay);
            steps.Update(null, 2f);
            steps.Update(null, 2.16f);

            Assert.AreEqual(PinchSteps.Step.Closed, steps.Update(true, 5f));

            steps.Reset();
            Assert.AreEqual(PinchSteps.Step.Pinch, steps.Current);
        }
    }
}
