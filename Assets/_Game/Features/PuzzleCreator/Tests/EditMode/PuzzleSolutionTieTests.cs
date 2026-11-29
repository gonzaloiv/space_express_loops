using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    public class PuzzleSolutionTieTests
    {
        [Test]
        public void RequiresPushes_AcceptsOnlyAZoneThatChangesThePusher()
        {
            PuzzleData puzzle = Field();
            PuzzleSolutionContext context = Context(puzzle, true);

            Assert.IsTrue(context.AcceptsPushes(new[] { Zone(0.45f) }));
            Assert.IsFalse(context.AcceptsPushes(new[] { Zone(0f) }));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void WithoutTheTie_ACoveringZonePasses()
        {
            PuzzleData puzzle = Field();
            PuzzleSolutionContext context = Context(puzzle, false);

            Assert.IsTrue(context.AcceptsPushes(new[] { Zone(0f) }));
            Object.DestroyImmediate(puzzle);
        }

        private static PuzzleSolutionContext Context(PuzzleData puzzle, bool requiresPushes)
        {
            SpaceShapingSettings settings = ScriptableObject.CreateInstance<SpaceShapingSettings>();
            PuzzleSolutionContext context = PuzzleSolutionContext.Create(
                puzzle, PuzzleSimSettings.From(settings), PuzzleMechanism.Clear, requiresPushes);
            Object.DestroyImmediate(settings);
            return context;
        }

        private static PuzzleData Field()
        {
            PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
            puzzle.origin = new Vector3(-1f, 0f, 0f);
            puzzle.destination = new Vector3(1f, 0f, 0f);
            puzzle.sources = new[]
            {
                new PuzzleSource
                {
                    home = new Vector3(0f, 0f, 0.45f),
                    scale = 0.4f,
                    pushes = true
                }
            };
            return puzzle;
        }

        private static PuzzleZone Zone(float z) =>
            PuzzleZoneCandidates.Zone(new Vector3(0f, 0f, z), 0.2f, 0.6f, 0f);
    }
}
