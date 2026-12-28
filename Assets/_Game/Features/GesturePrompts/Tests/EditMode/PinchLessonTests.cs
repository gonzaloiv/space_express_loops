using NUnit.Framework;

namespace DigitalLove.Game.GesturePrompts.Tests
{
    public class PinchLessonTests
    {
        [TestCase(GestureKind.Exit, true)]
        [TestCase(GestureKind.Stars, true)]
        [TestCase(GestureKind.Spend, true)]
        [TestCase(GestureKind.Goal, false)]
        [TestCase(GestureKind.Move, false)]
        [TestCase(GestureKind.Enter, false)]
        public void ACommittedPinch_ClosesOnlyWhatThePlayerCannotActOn(GestureKind kind, bool closes)
        {
            Assert.AreEqual(closes, PinchLesson.ClosesOnPinch(kind));
        }

        [Test]
        public void Spend_WaitsForScaleAndStars()
        {
            Assert.IsTrue(PinchLesson.HoldsSpend(GestureKind.Scale));
            Assert.IsTrue(PinchLesson.HoldsSpend(GestureKind.Stars));
            Assert.IsFalse(PinchLesson.HoldsSpend(GestureKind.Exit));

            PinchLesson lesson = new();
            lesson.PinchCommitted(true);

            Assert.IsFalse(lesson.TakeSpend(true));
            Assert.IsTrue(lesson.TakeSpend(false));
        }

        [Test]
        public void Spend_ComesOncePerRun()
        {
            PinchLesson lesson = new();
            lesson.PinchCommitted(true);
            lesson.TakeSpend(false);

            lesson.PinchCommitted(true);

            Assert.IsFalse(lesson.TakeSpend(false));
        }

        [Test]
        public void AJobThatCannotFail_NeverShowsSpend()
        {
            PinchLesson lesson = new();

            lesson.PinchCommitted(false);

            Assert.IsFalse(lesson.TakeSpend(false));
        }

        [Test]
        public void ANewRun_StartsOver()
        {
            PinchLesson lesson = new();
            lesson.PinchCommitted(true);
            lesson.TakeSpend(false);
            lesson.MarkSpendShown();

            lesson.Reset();

            Assert.IsFalse(lesson.SpendShown);
            lesson.PinchCommitted(true);
            Assert.IsTrue(lesson.TakeSpend(false));
        }
    }
}
