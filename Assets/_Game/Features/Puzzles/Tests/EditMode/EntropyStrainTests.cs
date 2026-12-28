using DigitalLove.Game.Spatial;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class EntropyStrainTests
    {
        [Test]
        public void AFreshJob_HasNoStrain()
        {
            EntropyStrain strain = EntropyStrain.From(PuzzleReadout.Pending(Session(false)));

            Assert.AreEqual(0f, strain.Drain);
            Assert.AreEqual(0f, strain.Danger);
        }

        [Test]
        public void ThePinchInFlight_DrainsTheRoom_AndGivesItBack()
        {
            SpaceShapingSession session = Session(false);

            Assert.AreEqual(0.3f, Pinch(session, 1.3f).Drain, 1e-4f);
            Assert.AreEqual(0.8f, Pinch(session, 1.8f).Drain, 1e-4f);
            Assert.AreEqual(0f, Pinch(session, 1f).Drain, 1e-4f);
        }

        [Test]
        public void CommittedSpend_StaysAndThePinchAddsToIt()
        {
            SpaceShapingSession session = Session(false);
            session.ApplyZone(Zone(1.4f));

            Assert.AreEqual(0.6f, Pinch(session, 1.6f).Drain, 1e-4f);
        }

        [Test]
        public void Danger_StartsOnlyPastZero_AndEndsWhenTheHandsReturn()
        {
            SpaceShapingSession session = Session(false);

            Assert.AreEqual(0f, Pinch(session, 2f).Danger, 1e-4f);
            Assert.AreEqual(1f, Pinch(session, 2.5f).Danger, 1e-4f);
            Assert.AreEqual(1f, Pinch(session, 2.5f).Drain, 1e-4f);
            Assert.AreEqual(0f, Pinch(session, 1.5f).Danger, 1e-4f);
        }

        [Test]
        public void AJobThatCannotFail_NeverStrainsTheRoom()
        {
            EntropyStrain strain = Pinch(Session(true), 2.8f);

            Assert.AreEqual(0f, strain.Drain);
            Assert.AreEqual(0f, strain.Danger);
        }

        private static EntropyStrain Pinch(SpaceShapingSession session, float scale)
        {
            session.PreviewZone(Zone(scale));
            return EntropyStrain.From(PuzzleReadout.Pending(session));
        }

        // A budget of 1, so a pinch from 1 to scale s spends s - 1 of it.
        private static SpaceShapingSession Session(bool noFail)
        {
            SpaceShapingSetup setup = TestSetups.Content();
            setup.EntropyBudget = 1f;
            setup.NoFail = noFail;
            return new SpaceShapingSession(setup);
        }

        private static SpaceZone Zone(float scale) =>
            new(new Vector3(-2f, 0f, 0f), Vector3.one, scale, 0f);
    }
}
