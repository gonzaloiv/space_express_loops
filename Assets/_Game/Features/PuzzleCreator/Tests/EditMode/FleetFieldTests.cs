using System.Collections.Generic;
using DigitalLove.Game.SpaceShaping;
using DigitalLove.Game.Spatial;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    // The snapshot an off-thread probe runs on must carry every value the synchronous bake reads;
    // these checks lock the projection and the probe's per-zone reporting.
    public class FleetFieldTests
    {
        private const float A = 0.15f;
        private const float Radius = 0.08f;
        private const float CubeSize = 0.2f;

        private SpaceShapingSettings settings;
        private PuzzleSimSettings sim;
        private PuzzleBrief brief;
        private PuzzleData field;

        [OneTimeSetUp]
        public void SetUp()
        {
            settings = ScriptableObject.CreateInstance<SpaceShapingSettings>();
            sim = PuzzleSimSettings.From(settings);
            PuzzleSeed seed = ScriptableObject.CreateInstance<PuzzleSeed>();
            seed.seed = 13;
            seed.translatable = true;
            seed.ships = 2;
            brief = PuzzleBrief.From(seed, settings);
            Object.DestroyImmediate(seed);
            field = Field();
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(field);
            Object.DestroyImmediate(settings);
        }

        [Test]
        public void Snapshot_BuildsTheSameSetup()
        {
            SpaceShapingSetup direct = SpaceShapingSetup.Build(field, sim);
            SpaceShapingSetup snapshot = FleetField.From(field, sim).ToSetup();

            Assert.AreEqual(direct.Origin, snapshot.Origin);
            Assert.AreEqual(direct.Destination, snapshot.Destination);
            Assert.AreEqual(direct.MaxSteps, snapshot.MaxSteps);
            Assert.AreEqual(direct.LaunchSpeed, snapshot.LaunchSpeed, 1e-6f);
            Assert.AreEqual(direct.EntropyBudget, snapshot.EntropyBudget, 1e-6f);
            Assert.AreEqual(direct.NoFail, snapshot.NoFail);
            Assert.AreEqual(direct.NoGrade, snapshot.NoGrade);
            Assert.AreEqual(direct.Sim.CaptureRadius, snapshot.Sim.CaptureRadius, 1e-6f);
            Assert.AreEqual(direct.Sim.ZoneFalloff, snapshot.Sim.ZoneFalloff, 1e-6f);
            AssertSameSources(direct.Sources, snapshot.Sources);
            AssertSameShips(direct.Ships, snapshot.Ships);
        }

        // This field is deliberately inert: every candidate cube sits on a ship endpoint, so nothing is
        // rescued. The test is that the probe walks the whole candidate space and that a pre-cancelled
        // token walks none of it; it does not pass on a bare "not found".
        [Test]
        public void Probe_WalksEveryZoneAndStopsOnCancel()
        {
            FleetField fleet = FleetField.From(field, sim);
            int zones = 0;

            FleetZoneResult found = new PuzzleMultiShipProbe(fleet, brief).Find(
                System.Threading.CancellationToken.None, () => zones++);

            Assert.AreEqual(ExpectedZones(fleet), zones);
            Assert.IsFalse(found.Found);

            System.Threading.CancellationTokenSource cancel = new();
            cancel.Cancel();
            int cancelledZones = 0;
            FleetZoneResult stopped = new PuzzleMultiShipProbe(fleet, brief).Find(
                cancel.Token, () => cancelledZones++);
            cancel.Dispose();

            Assert.AreEqual(0, cancelledZones);
            Assert.IsFalse(stopped.Found);
        }

        [Test]
        public void WithBodies_MarksTheRunsAndLeavesTheSnapshotAlone()
        {
            PuzzleData asset = BodyField();
            FleetField fleet = FleetField.From(asset, sim);
            PuzzleBrief bodyBrief = brief;
            bodyBrief.Anchors = 1;
            bodyBrief.Pushes = 1;

            FleetField marked = fleet.WithBodies(
                asset.ships, bodyBrief, out PuzzleBakeStatus status);
            FleetField again = fleet.WithBodies(asset.ships, bodyBrief, out _);

            Assert.AreEqual(PuzzleBakeStatus.Baked, status);
            Assert.IsNotNull(marked);
            Assert.IsNotNull(again);
            AssertBodies(marked, 1, 1);
            AssertBodies(again, 1, 1);
            AssertBodies(fleet, 0, 0);
            SourceSpec[] setup = marked.ToSetup().Sources;
            Assert.AreEqual(1, Count(setup, true, false));
            Assert.AreEqual(1, Count(setup, false, true));
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void BodyMarking_ShippedFieldMatchesTheSnapshot()
        {
            PuzzleData asset = BodyField();
            FleetField fleet = FleetField.From(asset, sim);
            PuzzleBrief body = brief;
            body.Anchors = 1;
            body.Pushes = 1;
            FleetField marked = fleet.WithBodies(asset.ships, body, out _);
            PuzzleSource[] shipped = (PuzzleSource[])asset.sources.Clone();

            Assert.AreEqual(
                PuzzleBakeStatus.Baked, PuzzleBrokenBodyChoice.MarkBodies(shipped, asset.ships, 1, 1));
            for (int i = 0; i < shipped.Length; i++)
            {
                Assert.AreEqual(marked.Sources[i].fixedMass, shipped[i].fixedMass, $"anchor {i}");
                Assert.AreEqual(marked.Sources[i].pushes, shipped[i].pushes, $"push {i}");
            }

            Object.DestroyImmediate(asset);
        }

        [Test]
        public void WithBodies_NarrowsTheCubeRangeBeforeTheProbe()
        {
            PuzzleData asset = BodyField();
            asset.sources[3].scale = 0.2f;
            asset.cubeSizeMax = 0.2f;
            FleetField fleet = FleetField.From(asset, sim);
            PuzzleBrief body = brief;
            body.Anchors = 1;

            FleetField marked = fleet.WithBodies(
                asset.ships, body, out PuzzleBakeStatus status);

            Assert.AreEqual(PuzzleBakeStatus.Baked, status);
            Assert.Less(marked.CubeSizeMax, 0.2f, "the body field kept the anchor's range");
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void ConfirmZone_RecomputesTheCubeRangeAfterAnchors()
        {
            PuzzleData asset = BodyField();
            asset.sources[3].scale = 0.2f;
            asset.ships[1].origin = asset.origin;
            asset.cubeSizeMin = 0.2f;
            asset.cubeSizeMax = 0.2f;
            FleetField fleet = FleetField.From(asset, sim);
            PuzzleBrief body = brief;
            body.Anchors = 1;
            body.Pushes = 0;
            body.Relation = PuzzleShipRelation.FanOut;
            FleetZoneResult found = new(
                true, default, new List<PuzzleShipRescue>(), null,
                new FleetBodyPass(asset.ships, PuzzleBakeStatus.Baked));

            PuzzleMultiShipBake.ConfirmZone(asset, fleet, found, body);

            Assert.Less(asset.cubeSizeMax, 0.2f, "the anchor's scale widened the cube");
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void WithBodies_NoScalablePlanet_IsRejected()
        {
            PuzzleData asset = ScalableField();
            FleetField fleet = FleetField.From(asset, sim);
            PuzzleBrief body = brief;
            body.Anchors = 2;

            FleetField marked = fleet.WithBodies(
                asset.ships, body, out PuzzleBakeStatus status);

            Assert.IsNull(marked);
            Assert.AreEqual(PuzzleBakeStatus.NoScalablePlanet, status);
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void WithBodies_AnchorRankPicksTheNextEligibleAnchor()
        {
            PuzzleData asset = RankedField();
            FleetField fleet = FleetField.From(asset, sim);
            PuzzleBrief body = brief;
            body.Anchors = 1;
            body.Pushes = 0;

            Assert.AreEqual(2, PuzzleBrokenBodyChoice.AnchorCandidates(fleet.Sources, asset.ships));
            FleetField first = fleet.WithBodies(asset.ships, body, 0, out _);
            FleetField second = fleet.WithBodies(asset.ships, body, 1, out _);

            int firstIndex = FixedIndex(first);
            int secondIndex = FixedIndex(second);
            Assert.GreaterOrEqual(firstIndex, 0);
            Assert.GreaterOrEqual(secondIndex, 0);
            Assert.AreNotEqual(firstIndex, secondIndex);
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void Snapshot_DoesNotAliasTheAsset()
        {
            FleetField snapshot = FleetField.From(field, sim);
            field.sources[0].scale = 0.25f;
            field.ships[0].origin = new Vector3(9f, 9f, 9f);

            Assert.AreEqual(Radius, snapshot.Sources[0].scale, 1e-6f);
            Assert.AreEqual(-A, snapshot.Ships[0].origin.x, 1e-6f);
        }

        private int ExpectedZones(FleetField fleet)
        {
            const int ScaleSamples = 13;   // PuzzleMultiShipProbe's sample count
            return PuzzleZoneCandidates.Centres(fleet, fleet.CubeSizeMax).Length
                * PuzzleZoneCandidates.Sizes(fleet).Length
                * PuzzleZoneCandidates.Scales(sim, ScaleSamples).Length;
        }

        private static void AssertSameSources(SourceSpec[] direct, SourceSpec[] snapshot)
        {
            Assert.AreEqual(direct.Length, snapshot.Length);
            for (int i = 0; i < direct.Length; i++)
            {
                Assert.AreEqual(direct[i].Home, snapshot[i].Home);
                Assert.AreEqual(direct[i].InitialScale, snapshot[i].InitialScale, 1e-6f);
                Assert.AreEqual(direct[i].Name, snapshot[i].Name);
                Assert.AreEqual(direct[i].CentreOnly, snapshot[i].CentreOnly);
                Assert.AreEqual(direct[i].FixedMass, snapshot[i].FixedMass);
            }
        }

        private static void AssertSameShips(ShipSpec[] direct, ShipSpec[] snapshot)
        {
            Assert.AreEqual(direct.Length, snapshot.Length);
            for (int i = 0; i < direct.Length; i++)
            {
                Assert.AreEqual(direct[i].Origin, snapshot[i].Origin);
                Assert.AreEqual(direct[i].Destination, snapshot[i].Destination);
                Assert.AreEqual(direct[i].CaptureRadius, snapshot[i].CaptureRadius, 1e-6f);
            }
        }

        private static PuzzleData BodyField()
        {
            PuzzleData puzzle = Field();
            puzzle.sources = new[]
            {
                Planet(puzzle.origin, "a"),
                Planet(puzzle.destination, "b"),
                Planet(new Vector3(0f, A, 0f), "c"),
                Planet(new Vector3(0f, 0f, 0f), "anchor"),
                Planet(new Vector3(0.15f, 0f, 0.12f), "push")
            };
            return puzzle;
        }

        private static void AssertBodies(FleetField fleet, int fixedMass, int pushes)
        {
            int fixedCount = 0;
            int pushCount = 0;
            for (int i = 0; i < fleet.Sources.Length; i++)
            {
                if (fleet.Sources[i].fixedMass)
                    fixedCount++;
                if (fleet.Sources[i].pushes)
                    pushCount++;
            }

            Assert.AreEqual(fixedMass, fixedCount);
            Assert.AreEqual(pushes, pushCount);
        }

        private static int Count(SourceSpec[] sources, bool fixedMass, bool pushes)
        {
            int count = 0;
            for (int i = 0; i < sources.Length; i++)
                if (sources[i].FixedMass == fixedMass && sources[i].Pushes == pushes)
                    count++;

            return count;
        }

        private static PuzzleData ScalableField()
        {
            PuzzleData puzzle = Field();
            puzzle.sources = new[]
            {
                Planet(puzzle.origin, "a"),
                Planet(puzzle.destination, "b"),
                Planet(Vector3.zero, "anchor-a"),
                Planet(new Vector3(0.05f, 0f, 0f), "anchor-b")
            };
            return puzzle;
        }

        private static PuzzleData RankedField()
        {
            PuzzleData puzzle = Field();
            puzzle.sources = new[]
            {
                Planet(puzzle.origin, "a"),
                Planet(puzzle.destination, "b"),
                Planet(new Vector3(-0.05f, 0f, 0f), "left"),
                Planet(new Vector3(0.05f, 0f, 0f), "right"),
                Planet(new Vector3(0f, A, 0f), "c"),
                Planet(new Vector3(0f, -0.05f, 0f), "bottom")
            };
            return puzzle;
        }

        private static int FixedIndex(FleetField fleet)
        {
            for (int i = 0; i < fleet.Sources.Length; i++)
                if (fleet.Sources[i].fixedMass)
                    return i;

            return -1;
        }

        private static PuzzleData Field()
        {
            PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
            puzzle.origin = new Vector3(-A, 0f, 0f);
            puzzle.destination = new Vector3(A, 0f, 0f);
            puzzle.sources = new[]
            {
                Planet(puzzle.origin, "a"),
                Planet(puzzle.destination, "b"),
                Planet(new Vector3(0f, A, 0f), "c")
            };
            puzzle.ships = new[]
            {
                new PuzzleShip
                {
                    origin = puzzle.origin,
                    destination = puzzle.destination,
                    captureRadius = Radius * 0.5f
                },
                new PuzzleShip
                {
                    origin = puzzle.destination,
                    destination = new Vector3(0f, A, 0f),
                    captureRadius = Radius * 0.5f
                }
            };
            puzzle.cubeSizeMin = CubeSize;
            puzzle.cubeSizeMax = CubeSize;
            puzzle.captureRadius = Radius * 0.5f;
            puzzle.translatable = true;
            puzzle.zones = 1;
            puzzle.entropyBudget = 2f;
            return puzzle;
        }

        private static PuzzleSource Planet(Vector3 home, string name) => new()
        {
            home = home,
            scale = Radius,
            name = name
        };
    }
}
