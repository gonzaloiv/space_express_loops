using DigitalLove.Game.Spatial;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class RepulsorFieldTests
    {
        [Test]
        public void PushedSource_BuildsANegativeStrength()
        {
            SpaceShapingSession session = Session();
            SpacetimeField field = session.BuildField();

            Assert.Less(field.Sources[0].Strength, 0f);
        }

        [Test]
        public void AccelerationAtAPoint_PushesAway()
        {
            SpaceShapingSession session = Session();
            SpacetimeField field = session.BuildField();
            Vector3 pusher = new(0f, 0f, 0.45f);
            Vector3 point = new(0f, 0.3f, 0.45f);

            Vector3 acceleration = field.Acceleration(point);

            Assert.Greater(Vector3.Dot(acceleration, point - pusher), 0f);
        }

        [Test]
        public void ShrinkingARepulsor_TurnsAFailedRunIntoAnArrival()
        {
            SpaceShapingSession session = TrajectorySession();
            TrajectoryResult start = session.Simulate();
            Assert.AreNotEqual(TrajectoryOutcome.Arrive, start.Outcome);

            session.ApplyZone(new SpaceZone(
                new Vector3(0f, 0f, 0.5f), Vector3.one * 0.2f, 0.1f, 0f));
            TrajectoryResult solved = session.Simulate();

            Assert.AreEqual(TrajectoryOutcome.Arrive, solved.Outcome);
        }

        private static SpaceShapingSession TrajectorySession()
        {
            PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
            puzzle.origin = new Vector3(-1f, 0f, 0f);
            puzzle.destination = new Vector3(1f, 0f, 0f);
            puzzle.captureRadius = 0.063f;
            puzzle.sources = new[]
            {
                new PuzzleSource { home = new Vector3(0f, 0f, 0.5f), scale = 0.8f, pushes = true }
            };
            SpaceShapingSettings settings = ScriptableObject.CreateInstance<SpaceShapingSettings>();
            settings.launchSpeedFactor = 1.2f;
            SpaceShapingSession session = new(
                SpaceShapingSetup.Build(puzzle, PuzzleSimSettings.From(settings)));
            Object.DestroyImmediate(settings);
            Object.DestroyImmediate(puzzle);
            return session;
        }

        private static SpaceShapingSession Session()
        {
            PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
            puzzle.origin = new Vector3(-1f, 0f, 0f);
            puzzle.destination = new Vector3(1f, 0f, 0f);
            puzzle.sources = new[]
            {
                new PuzzleSource { home = new Vector3(0f, 0f, 0.45f), scale = 0.4f, pushes = true }
            };
            SpaceShapingSettings settings = ScriptableObject.CreateInstance<SpaceShapingSettings>();
            SpaceShapingSession session = new(
                SpaceShapingSetup.Build(puzzle, PuzzleSimSettings.From(settings)));
            Object.DestroyImmediate(settings);
            Object.DestroyImmediate(puzzle);
            return session;
        }
    }
}
