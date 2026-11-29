using DigitalLove.Game.Spatial;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    // The field stays organic: a pinch spends whenever it changes its region's scale, including over
    // empty space or a fixed body. Only a pinch that changes nothing is refused.
    public class PinchRefusalTests
    {
        private const float EmptyX = 2f;

        [Test]
        public void NoScaleChange_IsRefused()
        {
            SpaceShapingSession session = new(TestSetups.Session(100));

            session.PreviewZone(Zone(EmptyX, 1f));

            Assert.IsFalse(session.TryCommitPreview(out ZoneRefusal refusal));
            Assert.AreEqual(ZoneRefusal.NoEffect, refusal);
            Assert.AreEqual(0, session.CommandCount);
            Assert.AreEqual(0f, session.EntropySpent);
            Assert.AreEqual(0, session.Zones.Count);
        }

        [Test]
        public void EmptySpace_Spends()
        {
            SpaceShapingSession session = new(TestSetups.Session(100));

            session.PreviewZone(Zone(EmptyX, 1.5f));

            Assert.IsTrue(session.TryCommitPreview(out ZoneRefusal refusal));
            Assert.AreEqual(ZoneRefusal.None, refusal);
            Assert.AreEqual(1, session.CommandCount);
            Assert.AreEqual(0.5f, session.EntropySpent, 0.0001f);
            Assert.AreEqual(1, session.Zones.Count);
        }

        [Test]
        public void FixedSource_SpendsWithoutScaling()
        {
            SpaceShapingSetup setup = TestSetups.Session(100);
            setup.Sources = new[]
            {
                new SourceSpec
                {
                    Home = Vector3.zero,
                    InitialScale = 0.2f,
                    MinScale = 0.2f,
                    MaxScale = 0.2f,
                    FixedMass = true
                }
            };
            SpaceShapingSession session = new(setup);

            session.PreviewZone(new SpaceZone(Vector3.zero, Vector3.one * 0.5f, 1.5f, 0f));

            Assert.IsTrue(session.TryCommitPreview(out ZoneRefusal refusal));
            Assert.AreEqual(ZoneRefusal.None, refusal);
            Assert.AreEqual(1, session.CommandCount);
            Assert.AreEqual(0.5f, session.EntropySpent, 0.0001f);
            Assert.AreEqual(0.2f, session.GetScale(0), 0.0001f);
        }

        [Test]
        public void SameScaleAsTheRegion_IsRefused()
        {
            SpaceShapingSession session = new(TestSetups.Session(100));
            session.ApplyZone(Zone(EmptyX, 1.5f));

            session.PreviewZone(Zone(EmptyX, 1.5f));

            Assert.IsFalse(session.TryCommitPreview(out ZoneRefusal refusal));
            Assert.AreEqual(ZoneRefusal.NoEffect, refusal);
            Assert.AreEqual(1, session.CommandCount);
            Assert.AreEqual(0.5f, session.EntropySpent, 0.0001f);
            Assert.AreEqual(1, session.Zones.Count);
        }

        [Test]
        public void InactiveZone_IsRefused()
        {
            SpaceShapingSession session = new(TestSetups.Session(100));

            session.PreviewZone(new SpaceZone(EmptyX * Vector3.right, Vector3.one * 0.5f, 0f, 0f));

            Assert.IsFalse(session.TryCommitPreview(out ZoneRefusal refusal));
            Assert.AreEqual(ZoneRefusal.NoEffect, refusal);
            Assert.AreEqual(0, session.CommandCount);
            Assert.AreEqual(0f, session.EntropySpent);
        }

        [Test]
        public void ScalableSource_Scales()
        {
            SpaceShapingSession session = new(TestSetups.Content());

            session.PreviewZone(new SpaceZone(new Vector3(-2f, 0f, 0f), Vector3.one, 1.5f, 0f));

            Assert.IsTrue(session.TryCommitPreview(out _));
            Assert.AreEqual(3f, session.GetScale(0), 0.0001f);
        }

        [Test]
        public void CoversScalable_IgnoresFixedAndOutsideSources()
        {
            SpaceZone zone = new(Vector3.zero, Vector3.one, 1f, 0f);
            SourceSpec fixedInside = new()
            {
                Home = Vector3.zero,
                InitialScale = 1f,
                MinScale = 1f,
                MaxScale = 1f,
                FixedMass = true
            };
            SourceSpec scalableOutside = new()
            {
                Home = new Vector3(3f, 0f, 0f),
                InitialScale = 1f,
                MinScale = 1f,
                MaxScale = 1f
            };
            SourceSpec scalableInside = new()
            {
                Home = Vector3.zero,
                InitialScale = 1f,
                MinScale = 1f,
                MaxScale = 1f
            };
            SourceSpec sunInside = new()
            {
                Home = Vector3.zero,
                InitialScale = 1f,
                MinScale = 1f,
                MaxScale = 1f,
                CentreOnly = true
            };

            Assert.IsFalse(zone.CoversScalable(new[] { fixedInside }));
            Assert.IsTrue(zone.CoversScalable(new[] { sunInside }));
            Assert.IsFalse(zone.CoversScalable(new[] { fixedInside, scalableOutside }));
            Assert.IsTrue(zone.CoversScalable(new[] { fixedInside, scalableOutside, scalableInside }));
        }

        private static SpaceZone Zone(float x, float scale) =>
            new(new Vector3(x, 0f, 0f), Vector3.one * 0.5f, scale, 0f);
    }
}
