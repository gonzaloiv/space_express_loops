using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    public class PuzzleBakeTests
    {
        private const int KnownSeed = 2;
        private const int PushedSeed = 38;
        private const string SettingsPath =
            "Assets/_Game/Features/PuzzleCreator/Data/SpaceShapingSettings.asset";

        private static SpaceShapingSettings settings;
        private static PuzzleSimSettings sim;
        private static PuzzleBrief brief;
        private static PuzzlePlanetListAsset planets;

        [OneTimeSetUp]
        public void FindSolvableField()
        {
            settings = ScriptableObject.CreateInstance<SpaceShapingSettings>();
            sim = PuzzleSimSettings.From(settings);
            PuzzleSeed source = ScriptableObject.CreateInstance<PuzzleSeed>();
            source.seed = KnownSeed;
            brief = PuzzleBrief.From(source, settings);
            Object.DestroyImmediate(source);

            planets = Planets();
            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, brief);
            Assert.AreEqual(PuzzleBakeStatus.Baked, result.Status, $"seed {KnownSeed} no longer bakes");
            Assert.IsNotNull(result.Puzzle);
            Object.DestroyImmediate(result.Puzzle);
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            if (planets != null)
                Object.DestroyImmediate(planets);
        }

        [Test]
        public void Bake_ProducesOneVerifiedVariant()
        {
            PuzzleData variant = Bake(out PuzzleZone[] solution);

            AssertVariant(variant, solution);
            Object.DestroyImmediate(variant);
        }

        [Test]
        public void Bake_RequestedRole_RejectsCheaperWrongRole()
        {
            PuzzleData baseline = Bake(out _, out PuzzleSolutionKind actual);
            PuzzleMechanism requested = actual == PuzzleSolutionKind.Curve
                ? PuzzleMechanism.Clear
                : PuzzleMechanism.Curve;
            PuzzleBrief role = brief;
            role.Mechanism = requested;

            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, role);

            Assert.IsNull(result.Puzzle, "a cheaper or equal wrong-role route must reject the seed");
            Assert.IsTrue(
                result.Status == PuzzleBakeStatus.WrongRoleRoute
                || result.Status == PuzzleBakeStatus.NotCleared
                || result.Status == PuzzleBakeStatus.NotCurved,
                $"unexpected status {result.Status}");

            Object.DestroyImmediate(baseline);
        }

        [Test]
        public void Bake_IsDeterministic()
        {
            PuzzleData first = Bake(out PuzzleZone[] firstSolution);
            PuzzleData second = Bake(out PuzzleZone[] secondSolution);

            Assert.AreEqual(first.entropyBudget, second.entropyBudget, 1e-4f);
            Assert.Less(Vector3.Distance(first.zoneCentre, second.zoneCentre), 1e-4f);
            Assert.AreEqual(firstSolution[0].scale, secondSolution[0].scale, 1e-4f);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }

        [Test]
        public void Bake_AnchoredField_MarksTheChord()
        {
            PuzzleBrief anchored = brief;
            anchored.Anchors = 1;

            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, anchored);

            Assert.AreEqual(PuzzleBakeStatus.Baked, result.Status, $"seed {KnownSeed} no longer bakes with an anchor");
            PuzzleData puzzle = result.Puzzle;
            int anchors = 0;
            for (int i = 0; i < puzzle.sources.Length; i++)
            {
                PuzzleSource source = puzzle.sources[i];
                if (source.centreOnly || !source.fixedMass)
                    continue;

                anchors++;
                Assert.IsTrue(
                    PuzzleRunGeometry.IsOnChord(
                        source.home, source.scale * 0.5f, puzzle.origin, puzzle.destination),
                    "the anchor is off the chord");
            }

            Assert.AreEqual(1, anchors);
            Object.DestroyImmediate(puzzle);
        }

        [Test]
        public void Bake_TooManyAnchors_ReportsNoAnchorCandidate()
        {
            PuzzleBrief anchored = brief;
            anchored.Anchors = 100;

            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, anchored);

            Assert.AreEqual(PuzzleBakeStatus.NoAnchorCandidate, result.Status);
        }

        [Test]
        public void Bake_TooManyPushes_ReportsNoPushCandidate()
        {
            PuzzleBrief pushed = brief;
            pushed.Pushes = 100;

            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, pushed);

            Assert.AreEqual(PuzzleBakeStatus.NoPushCandidate, result.Status);
        }

        [Test]
        public void Bake_PushedMultiZone_ReportsOneZone()
        {
            PuzzleBrief pushed = brief;
            pushed.Pushes = 1;
            pushed.Zones = 2;

            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, pushed);

            Assert.AreEqual(PuzzleBakeStatus.PushesNeedOneZone, result.Status);
        }

        [Test]
        [Explicit("Pinned push seed 38: run in the bake checkout")]
        public void Bake_PushedField_IsClearAndEditsThePusher()
        {
            Assert.IsTrue(
                TryBake(PushedSeed, PuzzleMechanism.Clear, 1, out PuzzleBakeResult result),
                $"seed {PushedSeed} no longer bakes a clear push field");
            Assert.AreEqual(PuzzleSolutionKind.Clear, result.Kind);
            AssertPusherChanged(result);
            Object.DestroyImmediate(result.Puzzle);
        }

        [Test]
        [Explicit("Pinned curved contracts: run in the bake checkout")]
        public void Bake_PushedCurve_NeverAcceptsANormalPlanetOnlyCurve()
        {
            SpaceShapingSettings contractSettings =
                UnityEditor.AssetDatabase.LoadAssetAtPath<SpaceShapingSettings>(SettingsPath);
            Assert.IsNotNull(contractSettings, SettingsPath);
            PuzzleSimSettings contractSim = PuzzleSimSettings.From(contractSettings);

            int baselines = 0;
            for (int i = 0; i < PuzzleJobContracts.All.Count; i++)
            {
                PuzzleJobContract contract = PuzzleJobContracts.All[i];
                if (contract.Mechanism != PuzzleMechanism.Curve
                    || contract.Ships > 1 || contract.Zones > 1 || contract.GrowOnly)
                    continue;

                if (!TryBakeContract(
                        contract, 0, contractSettings, contractSim, out PuzzleBakeResult baseline))
                    continue;

                baselines++;
                Object.DestroyImmediate(baseline.Puzzle);
                if (!TryBakeContract(
                        contract, 1, contractSettings, contractSim, out PuzzleBakeResult result))
                {
                    if (result.Status == PuzzleBakeStatus.NoPushCandidate
                        || result.Status == PuzzleBakeStatus.NoSolution)
                        continue;

                    Assert.That(
                        result.Status,
                        Is.EqualTo(PuzzleBakeStatus.WrongRoleRoute)
                            .Or.EqualTo(PuzzleBakeStatus.NotCurved),
                        $"{contract.Id}: a normal-only curve must be rejected by the push tie");
                    return;
                }

                AssertPusherChanged(result);
                Object.DestroyImmediate(result.Puzzle);
                return;
            }

            Assert.Inconclusive($"{baselines} curved contract baselines, no push proof");
        }

        [Test]
        public void Bake_AllNonEndpointChordPlanetsAnchored_ReportsNoScalablePlanet()
        {
            PuzzlePlanetListAsset field = ScriptableObject.CreateInstance<PuzzlePlanetListAsset>();
            field.planets = new[]
            {
                new PuzzleFieldPlanet(new Vector3(-0.3f, 0f, 0f), 0.02f, "start"),
                new PuzzleFieldPlanet(new Vector3(-0.05f, 0f, 0f), 0.02f, "left"),
                new PuzzleFieldPlanet(new Vector3(0.05f, 0f, 0f), 0.02f, "right"),
                new PuzzleFieldPlanet(new Vector3(0.3f, 0f, 0f), 0.02f, "end")
            };
            field.hasCandidate = true;
            field.candidateOrigin = new Vector3(-0.3f, 0f, 0f);
            field.candidateDestination = new Vector3(0.3f, 0f, 0f);
            PuzzleBrief anchored = new() { Anchors = 2, Zones = 1 };
            PuzzleSimSettings settings = new() { RunDistance = 0.6f };

            PuzzleBakeResult result = PuzzleFieldBake.Bake(field, settings, anchored);

            Assert.AreEqual(PuzzleBakeStatus.NoScalablePlanet, result.Status);
            Object.DestroyImmediate(field);
        }

        [Test]
        public void Bake_FixedAtTheBakedZone()
        {
            PuzzleData variant = Bake(out PuzzleZone[] solution);

            Assert.IsFalse(variant.translatable);
            Assert.AreEqual(1, variant.zones);
            Assert.AreEqual(1, variant.frames.Length);
            Assert.Less(Vector3.Distance(variant.frames[0].centre, solution[0].centre), 1e-4f);
            Object.DestroyImmediate(variant);
        }

        [Test]
        public void Bake_TutorialStartCrashes()
        {
            PuzzleBrief tutorial = brief;
            tutorial.NoFail = true;
            tutorial.Mechanism = PuzzleMechanism.Curve;

            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, tutorial);
            PuzzleData baked = result.Puzzle;

            if (baked == null)
            {
                Assert.IsTrue(
                    result.Status == PuzzleBakeStatus.StartNotBlocked
                    || result.Status == PuzzleBakeStatus.StartTooStraight);
                return;
            }

            PuzzleVerification check = PuzzleVerifier.Verify(baked, result.Solution, sim);
            Assert.AreEqual(TrajectoryOutcome.Crash, check.StartOutcome);
            Assert.GreaterOrEqual(
                PuzzleRunGeometry.MaxAngle(check.Start, baked.origin, baked.destination), 4f);
            float run = Vector3.Distance(baked.origin, baked.destination);
            float deviation = PuzzleRunGeometry.MaxChordDeviation(
                check.Start, baked.origin, baked.destination);
            Assert.GreaterOrEqual(deviation / run, 0.05f);
            Object.DestroyImmediate(baked);
        }

        [Test]
        public void Bake_FixedMultiZone_IsSearched()
        {
            PuzzleBrief multi = brief;
            multi.Zones = 2;

            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, multi);

            Assert.AreNotEqual(PuzzleBakeStatus.UnsupportedBrief, result.Status);
        }

        [Test]
        public void Frames_FixedShipsOnePerZone()
        {
            PuzzleData field = ScriptableObject.CreateInstance<PuzzleData>();
            field.zoneCentre = new Vector3(1f, 2f, 3f);
            PuzzleBrief fixedBrief = brief;
            fixedBrief.Translatable = false;
            PuzzleSolution solution = new()
            {
                Zones = new[]
                {
                    PuzzleZoneCandidates.Zone(new Vector3(0.1f, 0f, 0f), 0.2f, 1.4f, 0.5f),
                    PuzzleZoneCandidates.Zone(new Vector3(-0.1f, 0f, 0f), 0.2f, 0.6f, 0.5f)
                }
            };

            PuzzleFrame[] frames = PuzzleFieldBake.BuildFrames(field, solution, fixedBrief, sim);

            Assert.AreEqual(2, frames.Length);
            Assert.Less(Vector3.Distance(frames[0].centre, solution.Zones[0].centre), 1e-4f);
            Assert.AreEqual(0.2f, frames[0].size, 1e-4f);
            Assert.Less(Vector3.Distance(frames[1].centre, solution.Zones[1].centre), 1e-4f);
            Object.DestroyImmediate(field);
        }

        [Test]
        public void Frames_MovableShipsOneStart()
        {
            PuzzleData field = ScriptableObject.CreateInstance<PuzzleData>();
            field.zoneCentre = new Vector3(1f, 2f, 3f);
            PuzzleBrief movable = brief;
            movable.Translatable = true;
            PuzzleSolution solution = new()
            {
                Zones = new[] { PuzzleZoneCandidates.Zone(new Vector3(9f, 9f, 9f), 0.2f, 1.4f, 0.5f) }
            };

            PuzzleFrame[] frames = PuzzleFieldBake.BuildFrames(field, solution, movable, sim);

            Assert.AreEqual(1, frames.Length);
            Assert.Less(Vector3.Distance(frames[0].centre, field.zoneCentre), 1e-4f);
            Assert.AreEqual(0.2f, frames[0].size, 1e-4f);
            Object.DestroyImmediate(field);
        }

        private static bool TryBake(
            int seed, PuzzleMechanism mechanism, int pushes, out PuzzleBakeResult result)
        {
            PuzzleSeed source = ScriptableObject.CreateInstance<PuzzleSeed>();
            source.seed = seed;
            PuzzleBrief b = PuzzleBrief.From(source, settings);
            b.Mechanism = mechanism;
            b.Pushes = pushes;
            PuzzlePlanetListAsset list = PuzzleArtifactFactory.PlanetsFor(source, settings, seed);
            result = PuzzleFieldBake.Bake(list, sim, b);
            Object.DestroyImmediate(list);
            Object.DestroyImmediate(source);
            return result.Status == PuzzleBakeStatus.Baked;
        }

        private static bool TryBakeContract(
            PuzzleJobContract contract, int pushes, SpaceShapingSettings settings,
            PuzzleSimSettings sim, out PuzzleBakeResult result)
        {
            PuzzleSeed source = contract.CreateSeed();
            PuzzleBrief b = PuzzleBrief.From(source, settings);
            b.Pushes = pushes;
            PuzzlePlanetListAsset list = PuzzleArtifactFactory.PlanetsFor(
                source, settings, source.seed);
            result = PuzzleFieldBake.Bake(list, sim, b);
            Object.DestroyImmediate(list);
            Object.DestroyImmediate(source);
            return result.Status == PuzzleBakeStatus.Baked;
        }

        private static void AssertPusherChanged(PuzzleBakeResult result)
        {
            PuzzleSource pusher = default;
            bool found = false;
            for (int i = 0; i < result.Puzzle.sources.Length; i++)
            {
                if (!result.Puzzle.sources[i].pushes)
                    continue;

                pusher = result.Puzzle.sources[i];
                found = true;
                break;
            }

            Assert.IsTrue(found, "the bake marked no pusher");
            for (int i = 0; i < result.Solution.Length; i++)
            {
                float factor = result.Solution[i].ToSpaceZone().FactorAt(pusher.home);
                if (Mathf.Abs(factor - 1f) > 1e-4f)
                    return;
            }

            Assert.Fail("the answer does not edit the pusher");
        }

        private static PuzzleData Bake(out PuzzleZone[] solution) =>
            Bake(out solution, out _);

        private static PuzzleData Bake(out PuzzleZone[] solution, out PuzzleSolutionKind kind)
        {
            PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, brief);
            solution = result.Solution;
            kind = result.Kind;

            Assert.AreEqual(PuzzleBakeStatus.Baked, result.Status);
            Assert.IsNotNull(result.Puzzle);
            return result.Puzzle;
        }


        private static void AssertVariant(PuzzleData variant, PuzzleZone[] solution)
        {
            PuzzleVerification check = PuzzleVerifier.Verify(variant, solution, sim);

            Assert.IsTrue(check.StartFails, $"start outcome {check.StartOutcome}");
            Assert.IsTrue(check.Solved, $"solved outcome {check.SolvedOutcome}");
            Assert.Greater(check.StartMargin, 0f);
            Assert.Greater(variant.entropyBudget, 0f);
            Assert.IsNotNull(solution);
            Assert.AreEqual(1, solution.Length);
            Assert.IsTrue(ContainsSource(variant, solution[0]));
            Assert.AreEqual(1, variant.frames.Length);
            Assert.GreaterOrEqual(variant.frames[0].size, variant.cubeSizeMin - 1e-4f);
            Assert.LessOrEqual(variant.frames[0].size, variant.cubeSizeMax + 1e-4f);
            Assert.LessOrEqual(check.EntropySpent, variant.entropyBudget / 3f + 1e-3f);
        }

        private static bool ContainsSource(PuzzleData variant, PuzzleZone zone)
        {
            for (int i = 0; i < variant.sources.Length; i++)
            {
                Vector3 offset = variant.sources[i].home - zone.centre;
                if (Mathf.Abs(offset.x) <= zone.halfExtents.x
                    && Mathf.Abs(offset.y) <= zone.halfExtents.y
                    && Mathf.Abs(offset.z) <= zone.halfExtents.z)
                    return true;
            }

            return false;
        }

        private static PuzzlePlanetListAsset Planets()
        {
            PuzzleSeed seed = ScriptableObject.CreateInstance<PuzzleSeed>();
            seed.seed = KnownSeed;
            PuzzlePlanetListAsset list = PuzzleArtifactFactory.PlanetsFor(seed, settings, KnownSeed);
            Object.DestroyImmediate(seed);
            return list;
        }
    }
}
