using System.Collections.Generic;
using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    public class PuzzleRepulsorCheckTests
    {
        [Test]
        public void OffChordInReach_WithAnAnswerThatChangesIt_Passes()
        {
            PuzzleData puzzle = Field(Pusher(0.45f));
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0.45f) }, Contract(), failures);

            Assert.IsEmpty(failures, string.Join("\n", failures));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void OutOfReach_Fails()
        {
            PuzzleData puzzle = Field(Pusher(0.8f));
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0.8f) }, Contract(), failures);

            Assert.That(failures, Does.Contain("repulsor is out of reach"));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void OnChord_Fails()
        {
            PuzzleData puzzle = Field(Pusher(0.2f));
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0.2f) }, Contract(), failures);

            Assert.That(failures, Does.Contain("repulsor is on the chord"));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void AnswerThatMissesThePush_Fails()
        {
            PuzzleData puzzle = Field(Pusher(0.45f));
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0f) }, Contract(), failures);

            Assert.That(failures, Does.Contain("the answer misses the pushed body"));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void AnyMechanism_DoesNotDemandTheAnswer()
        {
            PuzzleData puzzle = Field(Pusher(0.45f));
            PuzzleJobContract contract = Contract();
            contract.Mechanism = PuzzleMechanism.Any;
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0f) }, contract, failures);

            Assert.That(failures, Does.Not.Contain("the answer misses the pushed body"));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void TwoPushers_OneChanged_Passes()
        {
            PuzzleData puzzle = Field(Pusher(0.45f), Pusher(-0.45f));
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0.45f) }, Contract(2), failures);

            Assert.IsEmpty(failures, string.Join("\n", failures));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void TwoPushers_NeitherChanged_FailsOnce()
        {
            PuzzleData puzzle = Field(Pusher(0.45f), Pusher(-0.45f));
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0f) }, Contract(2), failures);

            Assert.AreEqual(1, Count(failures, "the answer misses the pushed body"));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void CountMismatch_Fails()
        {
            PuzzleData puzzle = Field(Pusher(0.45f));
            PuzzleJobContract contract = Contract();
            contract.Pushes = 2;
            List<string> failures = new();

            PuzzleRepulsorCheck.Check(puzzle, new[] { Zone(0.45f) }, contract, failures);

            Assert.That(failures, Does.Contain("pushes 1, expected 2"));
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void ChangesPushes_NeedsAZoneAtThePusher()
        {
            PuzzleData pushed = Field(Pusher(0.45f));
            PuzzleData plain = Field();

            Assert.IsTrue(PuzzleRepulsorCheck.ChangesPushes(pushed, new[] { Zone(0.45f) }));
            Assert.IsFalse(PuzzleRepulsorCheck.ChangesPushes(pushed, new[] { Zone(0f) }));
            Assert.IsTrue(
                PuzzleRepulsorCheck.ChangesPushes(plain, new[] { Zone(0f) }),
                "a field with no pushes is vacuously fine");

            Object.DestroyImmediate(pushed);
            Object.DestroyImmediate(plain);
        }

        private static PuzzleData Field(params PuzzleSource[] sources)
        {
            PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
            puzzle.origin = new Vector3(-1f, 0f, 0f);
            puzzle.destination = new Vector3(1f, 0f, 0f);
            puzzle.sources = sources;
            return puzzle;
        }

        private static PuzzleSource Pusher(float z) => new()
        {
            home = new Vector3(0f, 0f, z),
            scale = 0.4f,
            pushes = true
        };

        private static PuzzleZone Zone(float z) =>
            PuzzleZoneCandidates.Zone(new Vector3(0f, 0f, z), 0.2f, 0.6f, 0f);

        private static int Count(List<string> failures, string message)
        {
            int count = 0;
            for (int i = 0; i < failures.Count; i++)
                if (failures[i] == message)
                    count++;

            return count;
        }

        private static PuzzleJobContract Contract(int pushes = 1) => new()
        {
            Pushes = pushes,
            Mechanism = PuzzleMechanism.Clear
        };
    }
}
