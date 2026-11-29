# Chapter 3 — anchors

**Status:** now · space shaping · updated 2026-11-29 — anchored planets for single-ship jobs: the
contract knob, the choice, the validator and the look. First of four broken-body plans: anchors →
[pinch refusal](chapter-3-pinch-refusal.md) (in parallel) → [repulsors](chapter-3-repulsors.md) (the
1 Dec gate) → [fleet bodies](chapter-3-fleet-bodies.md). The jobs are [chapter 3](../backlog/chapter-3-jobs.md).

**Bakes:** off the editor — the exit's Creator test bakes a field
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) ·
[chapters](../../design/chapters.md#chapter-3--broken-bodies-store-release) ·
[the cube](../../design/systems/cube.md) · [glossary](../../design/glossary.md)

## Goal

Two bodies the player meets with the verbs they already have; this plan lands the first.
**Anchored:** fused in place; the Wrap cannot change it, so the line bends through its neighbours.
Single-ship only; fleets get anchors in [fleet bodies](chapter-3-fleet-bodies.md).

## Units

### U1 — data and choice

- **Data.** `fixedMass` already means immovable end to end (`PuzzleSource`, `SourceSpec`,
  `SourceSpecs`, `SpaceZone.ApplyTo`, `SourceConstraints`); only the job-level selection is missing.
  Add an `Anchors` count to `PuzzleJobContract`, `CreateSeed`, `PuzzleSeed` and the `PuzzleBrief`
  struct (`PuzzleBrief.From` maps it; clamp at 0). `PuzzleJobSolver.Brief` and `PuzzleTestSetBuilder`
  derive from `CreateSeed`, so they need no separate change; tests that build a `PuzzleBrief` directly
  set the field explicitly.
- **Selection.** Add one pure `PuzzleBrokenBodyChoice` helper that takes the field's `PuzzleSource[]`
  and the chosen runs, and marks `fixedMass` (repulsors extend it later). An anchor must sit on the
  chord: distance to a run segment < body radius × the block-band factor, not an endpoint, not the sun;
  the order is deterministic. Put the test on `PuzzleRunGeometry.IsOnChord` (public); make the band
  factor public in place (simplest) or move it there and repoint its two callers, instead of calling
  the `internal` `PuzzleRunChoice.PlanetBlockBandFactor`. `PuzzleFieldBake.Apply` marks bodies **only
  when `!brief.IsMulti`**: a fleet's `PuzzleMultiShipSearch.Prepare` calls `Apply` too, and its first
  pass must stay pristine (a fleet `PuzzleSeedField` is therefore body-free; pass an explicit flag if
  that preview needs them). Mark after the run is picked; `PuzzleSunSources.WithSun` prepends the sun
  at index 0, so mark by home position, not by the pre-sun index. Then run `ApplyCubeRange` (move it
  below marking) on the marked `puzzle.sources`, skipping `fixedMass` and `centreOnly`, so anchors and
  the sun do not set the cube's bounds. Keep `Apply` (36 lines) under the 25-line method limit by
  extracting the run/sun/anchor setup. If fewer than `Anchors` candidates are on the chord, `Apply`
  fails before the solution search. Gate `brief.IsMulti && brief.Anchors > 0` in
  `PuzzleMultiShipSearch.Prepare` (`UnsupportedBrief`) until
  [fleet bodies](chapter-3-fleet-bodies.md) lands.
- **Bake rule.** `IsOnChord` is geometric and shared with the validator, so it works for any anchor
  count; a contract asking for more anchors than the chord offers fails rather than shipping fewer.
  Do not use `PuzzleStartFrame.SolvesInPlace` for this:
  `SpaceZone.ApplyTo` skips fixed sources, so a frame over an anchor changes nothing and the test
  cannot see it.
- Exit: pure choice tests (on-chord, not an endpoint or the sun, deterministic, too few candidates
  fails) in `Creator.Tests.EditMode`; a Creator test bakes an anchored single-ship field from a pinned
  seed and asserts the anchor count.

### U2 — validator and look

- **The validator.** `CheckSources` gains: the anchored planet count (`fixedMass && !centreOnly`, so
  a fixed sun never counts) matches `contract.Anchors`; anchors are not a ship endpoint, and lie on at
  least one stored ship's chord (the primary run for a single ship). Extract that rule into a small
  `PuzzleAnchorCheck` called from `CheckSources` (already 34 lines, over the 25-line method limit), and
  split `CheckSources` into sun, planet and anchor checks: the validator type is already 250 lines
  (256-line file), over the limit. Anchors count as blockers — `PuzzleRunBlockers`' rule stays
  unchanged (only its band-factor reference may move); the bake must still find an answer with a
  scalable planet. Do not add a zone-covers-a-blocker tie: the scalable-source rule plus the headset
  check (manual item 2) are the agreed guard. The rule is checked by `ShippedJobs_MeetTheContract` too.
- **The look.** `SpaceShapingSession` keeps the state; `IsFixed`, `Pushes` and the point queries live
  on `SpaceShapingSessionExtensions`, and `TryCommitPreview` hands the commit decision to
  `ZoneCommandLog`, so the session type stays under 250. `FieldPlanetBehaviour.Spawn` takes a small
  `FieldPlanetLook` struct as its fifth parameter (do not add flags to the existing four; the sun and
  endpoint call sites pass `default`; repulsors add their flag to the same struct), and `Spawn` resets
  the look on every pooled use. The marker is an authored child in `NodeBody`'s own anchor/push mark
  lists (separate from the endpoint ring's `marks`), parented under `body` so it scales, and follows
  `SetVisible`, `SetFade`/`SetStateDim` through `ApplyTint`; it does not stay lit while the planet
  fades on the map. Give `FieldPlanet.prefab`'s NodeBody a mark colour (its `markColor` is null) or a
  dedicated anchor colour. `Sun.prefab` is a variant of `FieldPlanet.prefab`, so the new mark is
  inherited: gate it on the anchor flag rather than assuming an empty list. Anchor marks follow
  visibility and dim through tint; `SetMarksShown` stays the endpoint ring's switch.
- Exit: pure validator tests (count, endpoint, off-chord rejected) in `Creator.Tests.EditMode`; the
  look flags reset on a pooled `Spawn` (a test assembly must reference `FieldContent`; none does
  today); the marker shows in the editor.

## Manual check (headset)

1. An anchored planet reads as locked before the first launch.
2. The anchored job is solved through the neighbours, not the anchor.
3. A pooled planet that was an anchor looks normal in the next job.
4. The sun and every endpoint planet show no anchor mark.
5. The anchor mark dims with the planet on the map, not stays lit.
6. Re-entering the job from the map keeps the same planet anchored and marked.

## Review (2026-11-29)

**Verdict:** landed and coherent. The code findings from the first review are resolved; the remaining
all-anchored bake test is in place and passes.

- **Resolved — session size.** `SpaceShapingSession` is 228 lines; `TryCommitPreview`
  (`SpaceShapingSession.cs:115-121`) delegates to `ZoneCommandLog.TryCommit`
  (`ZoneCommandLog.cs:64-77`), and `IsFixed`/`Pushes`/`MissGap` live on
  `SpaceShapingSessionExtensions`.
- **Resolved — empty scalable set.** `PuzzleCubeRange.Range` returns finite bounds when no scalable
  source remains (`PuzzleCubeRange.cs:35-40`), and `MarkBodies` fails with `NoScalablePlanet`
  (`PuzzleFieldBake.cs:85-111`); `CubeRange_NoScalableSource_StaysFinite` covers the guard.
- **Resolved — anchor placement reporting.** `MarkBodies` returns `NoAnchorCandidate` for a chord with
  too few candidates (`PuzzleFieldBake.cs:95`; status in `PuzzleBakeStatus.cs:24`), and
  `Bake_TooManyAnchors_ReportsNoAnchorCandidate` covers it.
- **Resolved — look coverage.** `FieldPlanetLookTests` asserts `IsAnchorMarkShown` on both spawn
  states (`FieldPlanetLookTests.cs:25,29`), not only `IsAnchored`.
- **Resolved — anchor marks vs `SetMarksShown`.** `NodeBody` enables anchor marks on
  `visible && anchored` (`NodeBody.cs:103-104`); `SetMarksShown` remains the endpoint ring's switch
  (`FieldPlanetSet.cs:53`).
- **Resolved — all-anchored bake test.** `HasScalableSource` excludes endpoints and runs when the
  brief asks for anchors; `Bake_AllNonEndpointChordPlanetsAnchored_ReportsNoScalablePlanet` builds a
  four-body chord whose two non-endpoint planets are both marked and asserts `NoScalablePlanet`
  (`PuzzleFieldBake.cs:105-123`; `PuzzleBakeTests.cs:141`). It passed in the Creator EditMode run on
  2026-11-29.
