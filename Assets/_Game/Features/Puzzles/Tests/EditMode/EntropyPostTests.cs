using DigitalLove.Game.Spatial;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class EntropyPostTests
    {
        private const float ThreeStars = PuzzleGrade.ThreeStarUse;
        private const float TwoStars = PuzzleGrade.TwoStarUse;

        [Test]
        public void FreshBudget_IsAFullPost_AndHoldsEveryStar()
        {
            EntropyPost post = new(0f, 0f, 0f, 0f);

            Assert.AreEqual(1f, post.RemainingTop, 1e-5f);
            Assert.AreEqual(1f, post.PreviewFrom, 1e-5f);
            Assert.AreEqual(StarHold.Held, post.Star(ThreeStars));
            Assert.AreEqual(StarHold.Held, post.Star(TwoStars));
            Assert.AreEqual(StarHold.Held, post.Star(1f));
        }

        [Test]
        public void SpendingCutsTheTop_AndThePreviewEatsBelowIt()
        {
            EntropyPost post = new(0.25f, 0.2f, 0.1f, 0f);

            Assert.AreEqual(0.75f, post.RemainingTop, 1e-5f);
            Assert.AreEqual(0.55f, post.PreviewFrom, 1e-5f);
            Assert.AreEqual(0.85f, post.LastEditTop, 1e-5f);
        }

        [Test]
        public void APinchThatCrossesALimit_PutsThatStarAtRisk()
        {
            EntropyPost post = new(ThreeStars - 0.05f, 0.1f, 0f, 0f);

            Assert.AreEqual(StarHold.AtRisk, post.Star(ThreeStars));
            Assert.AreEqual(StarHold.Held, post.Star(TwoStars));
        }

        [Test]
        public void SpendingPastALimit_LosesThatStar_ButExactlyOnItHolds()
        {
            Assert.AreEqual(StarHold.Held, new EntropyPost(ThreeStars, 0f, 0f, 0f).Star(ThreeStars));
            Assert.AreEqual(StarHold.Lost, new EntropyPost(ThreeStars + 0.05f, 0f, 0f, 0f).Star(ThreeStars));
        }

        [Test]
        public void Overflow_PutsTheLastStarAtRisk()
        {
            EntropyPost post = new(0.8f, 0.2f, 0f, 0.1f);

            Assert.AreEqual(StarHold.AtRisk, post.Star(1f));
            Assert.AreEqual(0f, post.PreviewFrom, 1e-5f);
        }

        [Test]
        public void TheLineBelowTheFoot_ShowsAtOnce_AndNeverOutgrowsItsLimit()
        {
            Assert.AreEqual(0f, new EntropyPost(1f, 0f, 0f, 0f).BelowFoot);
            Assert.Greater(new EntropyPost(1f, 0f, 0f, 0.1f).BelowFoot, 0.25f);
            Assert.Greater(new EntropyPost(1f, 0f, 0f, 2f).BelowFoot, new EntropyPost(1f, 0f, 0f, 1f).BelowFoot);
            Assert.Less(new EntropyPost(1f, 0f, 0f, 10f).BelowFoot, 1f);
        }

        [Test]
        public void Overshoot_IsZeroUnderAndAtTheBudget_AndGrowsPastIt()
        {
            Assert.AreEqual(0f, Pinched(1.5f).Overshoot, 1e-5f);
            Assert.AreEqual(0f, Pinched(2f).Overshoot, 1e-5f);
            Assert.AreEqual(0.4f, Pinched(2.4f).Overshoot, 1e-4f);
        }

        [Test]
        public void ReturningTheHands_TakesTheOvershootBackToZero()
        {
            SpaceShapingSession session = new(Setup(false));
            session.PreviewZone(Zone(2.4f));
            Assert.Greater(PuzzleReadout.Pending(session).Overshoot, 0f);

            session.PreviewZone(Zone(1f));

            Assert.AreEqual(0f, PuzzleReadout.Pending(session).Overshoot);
        }

        [Test]
        public void ALastLaunchPastZero_KeepsItsOvershoot()
        {
            SpaceShapingSession session = new(Setup(false));

            session.ApplyZone(Zone(2.4f));

            Assert.AreEqual(0.4f, PuzzleReadout.Pending(session).Overshoot, 1e-4f);
        }

        [Test]
        public void AJobThatCannotFail_NeverGoesBelowZero()
        {
            PuzzleReadout readout = Pinched(2.9f, true);

            Assert.AreEqual(0f, readout.Overshoot);
            Assert.AreEqual(0f, readout.BudgetUse);
        }

        private static PuzzleReadout Pinched(float scale, bool noFail = false)
        {
            SpaceShapingSession session = new(Setup(noFail));
            session.PreviewZone(Zone(scale));
            return PuzzleReadout.Pending(session);
        }

        // A budget of 1, so a pinch to scale s spends s - 1 of it.
        private static SpaceShapingSetup Setup(bool noFail)
        {
            SpaceShapingSetup setup = TestSetups.Content();
            setup.EntropyBudget = 1f;
            setup.NoFail = noFail;
            return setup;
        }

        private static SpaceZone Zone(float scale) =>
            new(new Vector3(-2f, 0f, 0f), Vector3.one, scale, 0f);
    }
}
