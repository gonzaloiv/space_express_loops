using UnityEditor;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.EditorTools
{
    public class PuzzleCreatorWindow : EditorWindow
    {
        private const float PreviewHeight = 240f;
        private const int SeedAttempts = 64;
        private const int MultiSeedAttempts = 12;

        [SerializeField] private PuzzleSeed seed;
        [SerializeField] private SpaceShapingSettings settings;
        [SerializeField] private PuzzleShapeAsset shape;
        [SerializeField] private PuzzlePlanetListAsset planets;

        private PuzzleData generated;
        private PuzzleZone[] generatedSolution;
        private PuzzleBakeStatus status;
        private PuzzleSolutionKind generatedKind;
        private Vector2 scroll;
        private FleetSearchRun fleetSearch;
        private PuzzleSeedTally fleetTally;
        private int fleetStart;

        [MenuItem("DigitalLove/Space Shaping/Puzzle Creator")]
        private static void Open() => GetWindow<PuzzleCreatorWindow>("Puzzle Creator");

        private void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            DrawInputs();
            DrawExport();
            DrawBake();
            DrawPreview();
            EditorGUILayout.EndScrollView();
        }

        private void DrawInputs()
        {
            seed = (PuzzleSeed)EditorGUILayout.ObjectField(
                "Seed asset", seed, typeof(PuzzleSeed), false);
            settings = (SpaceShapingSettings)EditorGUILayout.ObjectField(
                "Settings", settings, typeof(SpaceShapingSettings), false);
            shape = (PuzzleShapeAsset)EditorGUILayout.ObjectField(
                "Shape", shape, typeof(PuzzleShapeAsset), false);
            planets = (PuzzlePlanetListAsset)EditorGUILayout.ObjectField(
                "Planets", planets, typeof(PuzzlePlanetListAsset), false);
            DrawBrief();
        }

        private void DrawBrief()
        {
            if (seed == null)
            {
                EditorGUILayout.LabelField("Brief", "assign a seed");
                return;
            }

            EditorGUILayout.LabelField("Brief", BriefText(seed));
            EditorGUILayout.HelpBox("Edit the seed asset to change the brief.", MessageType.None);
        }

        private void DrawExport()
        {
            using (new EditorGUI.DisabledScope(seed == null || settings == null))
            {
                if (GUILayout.Button("Export shape"))
                    shape = PuzzleArtifactExporter.ExportShape(seed, settings);
            }

            using (new EditorGUI.DisabledScope(shape == null))
            {
                if (GUILayout.Button("Export planets"))
                    planets = PuzzleArtifactExporter.ExportPlanets(shape);
            }
        }

        private void DrawBake()
        {
            bool ready = seed != null && settings != null;
            using (new EditorGUI.DisabledScope(!ready || FleetSearchRun.IsRunning))
            {
                if (GUILayout.Button("Generate (rebuild)"))
                    Generate();

                if (GUILayout.Button($"Find working seed (from {CurrentSeed()})"))
                    FindSeed();

                if (GUILayout.Button("Save level"))
                    Save();
            }

            if (fleetSearch == null)
                return;

            EditorGUILayout.LabelField(
                "Fleet search",
                $"{fleetSearch.SeedsDone}/{fleetSearch.SeedsTotal} seeds · {fleetSearch.ZonesDone} zones");
            if (GUILayout.Button("Cancel fleet search"))
                fleetSearch.Cancel();
        }

        private int CurrentSeed() => seed != null ? seed.seed : 0;

        private void Generate()
        {
            shape = PuzzleArtifactExporter.ExportShape(seed, settings);
            planets = PuzzleArtifactExporter.ExportPlanets(shape);
            PuzzleSimSettings sim = PuzzleSimSettings.From(settings);
            PuzzleBrief brief = PuzzleBrief.From(seed, settings);
            if (brief.IsMulti)
            {
                GenerateMultiShip(sim, brief);
            }
            else
            {
                PuzzleBakeResult result = PuzzleFieldBake.Bake(planets, sim, brief);
                status = result.Status;
                generated = result.Puzzle;
                generatedSolution = result.Solution;
                generatedKind = result.Kind;
            }

            Repaint();
        }

        private void GenerateMultiShip(PuzzleSimSettings sim, PuzzleBrief brief)
        {
            PuzzleMultiShipResult result = PuzzleMultiShipBake.Bake(planets, sim, brief);
            status = result.Status;
            generated = result.Status == PuzzleBakeStatus.Baked ? result.Puzzle : null;
            generatedSolution = generated != null ? new[] { result.Solution } : null;
            generatedKind = result.Kind;
        }

        private void FindSeed()
        {
            if (seed == null || settings == null)
                return;

            PuzzleBrief brief = PuzzleBrief.From(seed, settings);
            if (brief.IsMulti)
            {
                StartFleetSearch(brief);
                return;
            }

            int start = CurrentSeed();
            PuzzleSeedScanResult result;
            try
            {
                result = PuzzleSeedScanner.Find(seed, settings, SeedAttempts, ReportProgress);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            ApplySeedResult(result, start);
        }

        // The fleet sweep runs on the task; the window only applies the seed it stopped on.
        private void StartFleetSearch(PuzzleBrief brief)
        {
            fleetStart = CurrentSeed();
            fleetTally = new PuzzleSeedTally();
            fleetSearch = FleetSearchRun.Start(
                new FleetSearchRequest(seed, settings, brief, fleetStart, MultiSeedAttempts),
                AddFleetSeed, FinishFleetSearch);

            // A failure inside Start runs the completion callback before Start returns, so the field
            // would hold a finished run; the gate is the truth.
            if (!FleetSearchRun.IsRunning)
                fleetSearch = null;
            Repaint();
        }

        private bool AddFleetSeed(int seedValue, PuzzleSeedScanResult candidate)
        {
            fleetTally.Add(candidate);
            return !candidate.Found;
        }

        private void FinishFleetSearch(FleetSearchOutcome outcome)
        {
            fleetSearch = null;
            if (fleetTally == null)
                return;

            if (outcome != FleetSearchOutcome.Completed)
            {
                fleetTally = null;
                Debug.LogWarning($"Puzzle creator: fleet search {outcome}.");
                Repaint();
                return;
            }

            PuzzleSeedScanResult result = fleetTally.Result();
            fleetTally = null;
            ApplySeedResult(result, fleetStart);
        }

        private void ApplySeedResult(PuzzleSeedScanResult result, int start)
        {
            status = result.Status;
            generatedKind = result.Kind;
            string report = ScanReport(result, start);
            if (!result.Found)
            {
                generated = null;
                generatedSolution = null;
                Debug.LogWarning($"Puzzle creator: no working seed. {report}");
                Repaint();
                return;
            }

            seed.seed = result.Seed;
            EditorUtility.SetDirty(seed);
            shape = PuzzleArtifactExporter.ExportShape(seed, settings);
            planets = PuzzleArtifactExporter.ExportPlanets(shape);
            generated = result.Puzzle;
            generatedSolution = result.Solution;
            PuzzleBrief brief = PuzzleBrief.From(seed, settings);
            string summary = brief.IsMulti
                ? $"{result.Puzzle.ships.Length} ship(s), {brief.Relation}"
                : $"{result.Puzzle.zones} zone(s), {result.Routes} route(s)";
            summary += $", {result.Kind}";
            Debug.Log($"Puzzle creator: seed {result.Seed} baked a verified level ({summary}). {report}");
            Repaint();
        }

        private void OnDisable()
        {
            fleetSearch?.Cancel();
        }

        private void ReportProgress(int done, int total)
        {
            EditorUtility.DisplayProgressBar(
                "Find working seed", $"Probing seed {CurrentSeed() + done - 1} ({done}/{total})...",
                done / (float)total);
        }

        private static string ScanReport(PuzzleSeedScanResult result, int start)
        {
            string text = $"scanned {result.Attempts} from {start}: {result.Baked} baked";
            if (result.Found)
                text += $", seed {result.Seed} ({result.Routes} route(s), {result.Kind})";
            if (result.Failures != null)
            {
                for (int i = 0; i < result.Failures.Length; i++)
                {
                    if (result.Failures[i] == 0)
                        continue;
                    text += $", {(PuzzleBakeStatus)i} {result.Failures[i]}";
                }
            }

            if (!result.Found && result.HasFailure)
                text += $", first failure {result.FirstFailure}";
            return text;
        }

        private void Save()
        {
            if (!HasGenerated())
                Generate();

            if (!HasGenerated())
            {
                Debug.LogWarning($"Puzzle creator: nothing to save ({status}).");
                return;
            }

            PuzzleArtifactExporter.SaveVariant(generated, planets.name);
            Debug.Log("Puzzle creator: saved the verified level.");
        }

        private bool HasGenerated() => generated != null;

        private void DrawPreview()
        {
            if (!HasGenerated())
            {
                MessageType type = status == PuzzleBakeStatus.Baked ? MessageType.Info : MessageType.Warning;
                EditorGUILayout.HelpBox(Message(status), type);
                return;
            }
            PuzzleData puzzle = generated;
            PuzzleVerification run = PuzzleVerifier.Verify(
                puzzle, generatedSolution, PuzzleSimSettings.From(settings));

            Rect area = GUILayoutUtility.GetRect(0f, PreviewHeight, GUILayout.ExpandWidth(true));
            PuzzlePreviewDraw.Draw(area, puzzle, run);

            EditorGUILayout.LabelField("Brief", BriefText(puzzle));
            EditorGUILayout.LabelField(
                "Start", $"{run.StartOutcome} (margin {run.StartMargin:F3} m)");
            EditorGUILayout.LabelField("Solution", run.SolvedOutcome.ToString());
            EditorGUILayout.LabelField(
                "Role", $"{run.Kind} (requested {seed.mechanism})");
            EditorGUILayout.LabelField(
                "Start angle", $"{PuzzleRunGeometry.MaxAngle(run.Start, puzzle.origin, puzzle.destination):F1}°");
            float startRunLength = Vector3.Distance(puzzle.origin, puzzle.destination);
            float startDeviation = PuzzleRunGeometry.MaxChordDeviation(
                run.Start, puzzle.origin, puzzle.destination);
            string deviationText = startRunLength > 0f
                ? $"{100f * startDeviation / startRunLength:F1}% ({startDeviation:F3} m)"
                : "—";
            EditorGUILayout.LabelField("Start deviation", deviationText);
            EditorGUILayout.LabelField(
                "Entropy", $"{run.EntropySpent:F2} / {puzzle.entropyBudget:F2}  {GradeText(puzzle, run)}");
            EditorGUILayout.LabelField("Cubes", FramesText(puzzle));
            EditorGUILayout.LabelField("Zones", puzzle.zones.ToString());
            EditorGUILayout.LabelField("Routes", puzzle.routes.ToString());
        }

        private static string FramesText(PuzzleData puzzle)
        {
            if (puzzle.frames == null || puzzle.frames.Length == 0)
                return "none";

            float min = puzzle.frames[0].size;
            float max = puzzle.frames[0].size;
            for (int i = 1; i < puzzle.frames.Length; i++)
            {
                min = Mathf.Min(min, puzzle.frames[i].size);
                max = Mathf.Max(max, puzzle.frames[i].size);
            }

            return Mathf.Approximately(min, max)
                ? $"{puzzle.frames.Length} × {min:F2} m"
                : $"{puzzle.frames.Length} · {min:F2}–{max:F2} m";
        }

        private static string GradeText(PuzzleData puzzle, PuzzleVerification run) =>
            puzzle.noGrade
                ? "(tutorial)"
                : $"({PuzzleGrade.Stars(run.EntropySpent, puzzle.entropyBudget)}★)";

        private static string BriefText(PuzzleSeed value) =>
            $"{BriefText(value.translatable, value.zones, value.resizable)}"
            + $" · {value.mechanism}"
            + $" · {Mathf.Max(1, value.ships)} ship(s) · {value.fieldShape}"
            + (value.ships > 1 ? $" · {value.relation}" : "")
            + (value.noFail || value.noGrade ? " · tutorial" : "");

        private static string BriefText(PuzzleData value) =>
            BriefText(value.translatable, value.zones, value.resizable)
            + $" · {ShipCount(value)} ship(s)"
            + (value.noFail || value.noGrade ? " · tutorial" : "");

        private static int ShipCount(PuzzleData puzzle) =>
            puzzle.ships != null && puzzle.ships.Length > 0 ? puzzle.ships.Length : 1;

        private static string BriefText(bool translatable, int zones, bool resizable) =>
            $"{(translatable ? "movable" : "fixed")} · {Mathf.Max(1, zones)} zone(s) · "
            + $"{(resizable ? "resizable" : "fixed size")}";

        private string Message(PuzzleBakeStatus status)
        {
            if (status == PuzzleBakeStatus.UnsupportedBrief)
                return "Rejected: this creator supports 1–3 zones.";

            if (status == PuzzleBakeStatus.UnsupportedMechanism)
                return "Rejected: Mixed needs at least two zones, and multi-ship role requests are "
                    + "not supported yet. Set Mechanism to Any.";

            if (status == PuzzleBakeStatus.NotCurved)
                return $"Rejected: no curve solution. The cheapest field solve is {generatedKind}. "
                    + "Use Find working seed.";

            if (status == PuzzleBakeStatus.NotCleared)
                return $"Rejected: no clear solution. The cheapest field solve is {generatedKind}. "
                    + "Use Find working seed.";

            if (status == PuzzleBakeStatus.NotMixed)
                return $"Rejected: no mixed clear+curve solution. The cheapest field solve is "
                    + $"{generatedKind}. Use Find working seed.";

            if (status == PuzzleBakeStatus.NoSolution)
                return IsMulti()
                    ? $"Rejected: no zone rescues {Mathf.Max(1, seed.ships)} runs with "
                        + $"{seed.relation} across a scale plateau. Raise Planet Count, or try another seed."
                    : "Rejected: no zone bends the bare run onto the destination. The field may be too "
                        + "dense. Use Find working seed.";

            if (status == PuzzleBakeStatus.SunAnswers)
                return "Rejected: a cube on the sun already solves it, and the sun rule is "
                    + "NoSunAnswer. Try another seed.";

            if (status == PuzzleBakeStatus.StartNotFailed)
                return "Rejected: the bare start already arrives. The level needs a failing start "
                    + "(a crash or a miss); use Find working seed.";

            if (status == PuzzleBakeStatus.StartNotBlocked)
                return "Rejected: the tutorial start misses. It must crash into a visible blocker; use Find "
                    + "working seed.";

            if (status == PuzzleBakeStatus.StartTooStraight)
                return "Rejected: the start path stays under 5% of the chord or 4° off it, too straight "
                    + "for a curve lesson. Use Find working seed.";

            if (status == PuzzleBakeStatus.WrongRole)
                return $"Rejected: the fleet's confirmed answer is {generatedKind}, not " +
                    $"{seed.mechanism}. The shrinking lesson needs a Clear field; try another seed.";

            if (status == PuzzleBakeStatus.WrongRoleRoute)
                return $"Rejected: a {generatedKind} route is at least as cheap as the requested "
                    + $"{seed.mechanism} route. The taught role must be the best answer; use Find working "
                    + "seed.";

            if (status == PuzzleBakeStatus.FewerZones)
                return "Rejected: a solution with fewer zones still arrives at the same cube size, so this "
                    + "seed does not teach the extra zone. Use Find working seed.";

            if (status == PuzzleBakeStatus.SingleRoute)
                return "Rejected: this level needs more routes so the player can choose. Use Find working "
                    + "seed.";

            if (status == PuzzleBakeStatus.Unverified)
                return "A solution was found but it did not verify inside the budget.";

            if (status == PuzzleBakeStatus.NoAnchorCandidate)
                return "Rejected: the run's chord has fewer non-endpoint planets than anchors. Use Find working seed.";

            if (status == PuzzleBakeStatus.NoPushCandidate)
                return "Rejected: the run has no off-chord planet within push reach for the requested "
                    + "repulsors. Use Find working seed.";

            if (status == PuzzleBakeStatus.PushesNeedOneZone)
                return "Rejected: repulsors are single-zone in this plan; set Zones to 1. Use Find working seed.";

            if (status == PuzzleBakeStatus.NoScalablePlanet)
                return "Rejected: every body left is anchored or the sun; the job needs a scalable neighbour. Use Find working seed.";

            return "Set the seed + settings, then Generate (it rebuilds the shape and planets first).";
        }

        private bool IsMulti() =>
            seed != null && settings != null && PuzzleBrief.From(seed, settings).IsMulti;
    }
}
