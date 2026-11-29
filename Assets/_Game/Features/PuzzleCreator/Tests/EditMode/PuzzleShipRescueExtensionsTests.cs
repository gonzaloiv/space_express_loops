using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    public class PuzzleShipRescueExtensionsTests
    {
        private PuzzleData field;
        private PuzzleSimSettings sim;
        private PuzzleBrief fanOut;
        private PuzzleBrief separate;

        [SetUp]
        public void SetUp()
        {
            field = Field();
            SpaceShapingSettings settings = ScriptableObject.CreateInstance<SpaceShapingSettings>();
            sim = PuzzleSimSettings.From(settings);
            fanOut = Brief(settings, PuzzleShipRelation.FanOut);
            separate = Brief(settings, PuzzleShipRelation.Separate);
            Object.DestroyImmediate(settings);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(field);
        }

        [Test]
        public void SelectShips_TakesRelatedRuns()
        {
            FleetField fleet = FleetField.From(field, sim);
            List<PuzzleShipRescue> rescued = new()
            {
                new PuzzleShipRescue(Origin, Destination, 0.1f),
                new PuzzleShipRescue(Origin, Top, 0.1f)
            };

            PuzzleShip[] ships = rescued.SelectShips(fleet, fanOut);

            Assert.IsNotNull(ships);
            Assert.AreEqual(2, ships.Length);
            Assert.IsTrue(PuzzleShipRescueExtensions.RelationHolds(ships, PuzzleShipRelation.FanOut));
        }

        [Test]
        public void SelectShips_TooFewOrWrongRelation_Rejects()
        {
            FleetField fleet = FleetField.From(field, sim);
            List<PuzzleShipRescue> one = new()
            {
                new PuzzleShipRescue(Origin, Destination, 0.1f)
            };
            List<PuzzleShipRescue> wrong = new()
            {
                new PuzzleShipRescue(Origin, Destination, 0.1f),
                new PuzzleShipRescue(Destination, Top, 0.1f)
            };

            Assert.IsNull(one.SelectShips(fleet, fanOut));
            Assert.IsNull(wrong.SelectShips(fleet, separate));
            Assert.IsFalse(PuzzleShipRescueExtensions.RelationHolds(
                wrong.SelectShips(fleet, fanOut), PuzzleShipRelation.FanOut));
        }

        private static PuzzleBrief Brief(SpaceShapingSettings settings, PuzzleShipRelation relation)
        {
            PuzzleSeed seed = ScriptableObject.CreateInstance<PuzzleSeed>();
            seed.seed = 13;
            seed.ships = 2;
            seed.relation = relation;
            PuzzleBrief brief = PuzzleBrief.From(seed, settings);
            Object.DestroyImmediate(seed);
            return brief;
        }

        private static PuzzleData Field()
        {
            PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
            puzzle.origin = Origin;
            puzzle.destination = Destination;
            puzzle.sources = new[]
            {
                Planet(Origin),
                Planet(Destination),
                Planet(Top)
            };
            puzzle.captureRadius = 0.04f;
            puzzle.cubeSizeMin = 0.2f;
            puzzle.cubeSizeMax = 0.2f;
            return puzzle;
        }

        private static PuzzleSource Planet(Vector3 home) => new()
        {
            home = home,
            scale = 0.08f
        };

        private static readonly Vector3 Origin = new(-0.5f, 0f, 0f);
        private static readonly Vector3 Destination = new(0.5f, 0f, 0f);
        private static readonly Vector3 Top = new(0f, 0.2f, 0f);
    }
}
