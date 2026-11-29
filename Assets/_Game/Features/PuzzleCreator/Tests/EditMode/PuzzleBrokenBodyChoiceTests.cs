using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    public class PuzzleBrokenBodyChoiceTests
    {
        [Test]
        public void Mark_OnChord_MarksTheFirstCandidate()
        {
            PuzzleSource onChord = Planet(Vector3.zero);
            PuzzleSource offChord = Planet(new Vector3(0f, 0.5f, 0f));
            PuzzleSource[] sources = { Sun(), offChord, Endpoint(-1f), onChord };

            Assert.IsTrue(PuzzleBrokenBodyChoice.Mark(sources, Vector3.left, Vector3.right, 1));

            Assert.IsTrue(sources[3].fixedMass);
            Assert.IsFalse(sources[1].fixedMass);
        }

        [Test]
        public void Mark_SkipsTheSunAndEndpoints()
        {
            PuzzleSource sun = Sun();
            PuzzleSource origin = Endpoint(-1f);
            PuzzleSource destination = Endpoint(1f);
            PuzzleSource onChord = Planet(Vector3.zero);
            PuzzleSource[] sources = { sun, origin, destination, onChord };

            Assert.IsTrue(PuzzleBrokenBodyChoice.Mark(sources, Vector3.left, Vector3.right, 1));

            Assert.IsFalse(sources[0].fixedMass);
            Assert.IsFalse(sources[1].fixedMass);
            Assert.IsFalse(sources[2].fixedMass);
            Assert.IsTrue(sources[3].fixedMass);
        }

        [Test]
        public void Mark_TooFewCandidates_FailsWithoutMarking()
        {
            PuzzleSource onChord = Planet(Vector3.zero);
            PuzzleSource[] sources = { Sun(), Endpoint(-1f), Endpoint(1f), onChord };

            Assert.IsFalse(PuzzleBrokenBodyChoice.Mark(sources, Vector3.left, Vector3.right, 2));
            Assert.IsFalse(sources[3].fixedMass);
        }

        [Test]
        public void Mark_IsDeterministic()
        {
            PuzzleSource first = Planet(new Vector3(-0.4f, 0f, 0f));
            PuzzleSource second = Planet(new Vector3(0.4f, 0f, 0f));
            PuzzleSource[] sources = { first, second };

            Assert.IsTrue(PuzzleBrokenBodyChoice.Mark(sources, Vector3.left, Vector3.right, 1));

            Assert.IsTrue(sources[0].fixedMass);
            Assert.IsFalse(sources[1].fixedMass);
        }

        [Test]
        public void Mark_EveryChordPlanet_LeavesEndpointsScalable()
        {
            PuzzleSource origin = Endpoint(-1f);
            PuzzleSource destination = Endpoint(1f);
            PuzzleSource first = Planet(Vector3.zero);
            PuzzleSource second = Planet(new Vector3(0.4f, 0f, 0f));
            PuzzleSource[] sources = { origin, destination, first, second };

            Assert.IsTrue(PuzzleBrokenBodyChoice.Mark(sources, Vector3.left, Vector3.right, 2));

            Assert.IsTrue(sources[2].fixedMass);
            Assert.IsTrue(sources[3].fixedMass);
            Assert.IsFalse(sources[0].fixedMass);
            Assert.IsFalse(sources[1].fixedMass);

            PuzzleCubeRange.Range(sources, out float min, out float max);
            Assert.IsFalse(float.IsNaN(min));
            Assert.Greater(min, 0f);
            Assert.IsFalse(float.IsNaN(max));
            Assert.Greater(max, 0f);
        }

        [Test]
        public void CubeRange_NoScalableSource_StaysFinite()
        {
            PuzzleSource[] sources =
            {
                Sun(),
                new() { home = Vector3.zero, scale = 0.2f, fixedMass = true },
                new() { home = new Vector3(1f, 0f, 0f), scale = 0.2f, fixedMass = true },
            };

            PuzzleCubeRange.Range(sources, out float min, out float max);

            Assert.IsFalse(float.IsNaN(min));
            Assert.IsFalse(float.IsInfinity(min));
            Assert.Greater(min, 0f);
            Assert.IsFalse(float.IsNaN(max));
            Assert.IsFalse(float.IsInfinity(max));
            Assert.Greater(max, 0f);
        }

        [Test]
        public void Mark_Zero_LeavesEverySourceAlone()
        {
            PuzzleSource[] sources = { Planet(Vector3.zero) };

            Assert.IsTrue(PuzzleBrokenBodyChoice.Mark(sources, Vector3.left, Vector3.right, 0));
            Assert.IsFalse(sources[0].fixedMass);
        }

        [Test]
        public void MarkPushes_TakesTheNearestOffChordCandidate()
        {
            PuzzleSource onChord = Planet(Vector3.zero);
            PuzzleSource near = PushPlanet(new Vector3(0f, 0f, 0.45f));
            PuzzleSource far = PushPlanet(new Vector3(0f, 0f, 0.6f));
            PuzzleSource[] sources = { onChord, far, near };

            Assert.IsTrue(PuzzleBrokenBodyChoice.MarkPushes(
                sources, Vector3.left, Vector3.right, 1));

            Assert.IsTrue(sources[2].pushes);
            Assert.IsFalse(sources[0].pushes);
            Assert.IsFalse(sources[1].pushes);
        }

        [Test]
        public void MarkPushes_OffReach_Fails()
        {
            PuzzleSource[] sources = { PushPlanet(new Vector3(0f, 0f, 0.8f)) };

            Assert.IsFalse(PuzzleBrokenBodyChoice.MarkPushes(
                sources, Vector3.left, Vector3.right, 1));
            Assert.IsFalse(sources[0].pushes);
        }

        [Test]
        public void MarkPushes_SkipsAnchors()
        {
            PuzzleSource anchor = Planet(new Vector3(0f, 0f, 0.45f));
            anchor.fixedMass = true;
            PuzzleSource push = PushPlanet(new Vector3(0f, 0f, 0.45f));
            PuzzleSource[] sources = { anchor, push };

            Assert.IsTrue(PuzzleBrokenBodyChoice.MarkPushes(
                sources, Vector3.left, Vector3.right, 1));

            Assert.IsFalse(sources[0].pushes);
            Assert.IsTrue(sources[1].pushes);
        }

        [Test]
        public void MarkPushes_IsDeterministic()
        {
            PuzzleSource first = PushPlanet(new Vector3(0f, 0f, 0.45f));
            PuzzleSource second = PushPlanet(new Vector3(0f, 0f, 0.45f));
            PuzzleSource[] sources = { first, second };

            Assert.IsTrue(PuzzleBrokenBodyChoice.MarkPushes(
                sources, Vector3.left, Vector3.right, 1));

            Assert.IsTrue(sources[0].pushes);
            Assert.IsFalse(sources[1].pushes);
        }

        private static PuzzleSource Sun() =>
            new() { home = new Vector3(0f, 0.1f, 0f), scale = 0.2f, centreOnly = true };

        private static PuzzleSource Planet(Vector3 home) =>
            new() { home = home, scale = 0.2f };

        private static PuzzleSource Endpoint(float x) =>
            new() { home = new Vector3(x, 0f, 0f), scale = 0.2f };

        private static PuzzleSource PushPlanet(Vector3 home) =>
            new() { home = home, scale = 0.4f };
    }
}
