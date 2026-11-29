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
