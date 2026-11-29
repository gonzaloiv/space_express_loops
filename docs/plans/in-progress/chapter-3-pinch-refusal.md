# Chapter 3 — pinch refusal

**Status:** now · space shaping · updated 2026-11-29 — the field stays organic: empty space, anchors
and fixed suns all spend and warp the metric, because a zone changes the field anywhere inside it. Only
a pinch that changes nothing (the region's scale is unchanged) is refused, and a movable job must start
on a frame that can scale a body. Runs alongside [anchors](chapter-3-anchors.md): it needs only
`fixedMass`, which exists. Group: [anchors](chapter-3-anchors.md) ·
[repulsors](chapter-3-repulsors.md) · [fleet bodies](../backlog/chapter-3-fleet-bodies.md).

**Bakes:** none — U3 re-places six shipped start frames; it does not re-bake a field.

**Related:** [plans board](../README.md) · [the cube](../../design/systems/cube.md) ·
[chapter 3](../backlog/chapter-3-jobs.md)

## Units

### U1 — refuse only a pinch that changes nothing

- Do **not** gate a pinch on covering a planet. A zone warps the metric and the lattice anywhere inside
  it (`LatticeWarp.cs:23-35`), divides the ship's position step where it flies through
  (`TrajectoryIntegrator.cs:40-60`) and a grow zone widens the step budget
  (`PuzzleStepBudget.cs:25-38`). Empty space, an anchor and a fixed sun are therefore real edits: they
  spend and warp. A planet only moves or scales when its centre is inside the cube
  (`SpaceZone.ApplyTo`, `SpaceZone.cs:65-77`); a zone does not pull planets.
- A pinch is `NoEffect` when it changes the region's scale: `zone.Scale` equals the reference for that
  region (the last committed command, or 1 on a fresh region), so `ZoneCommandLog`'s computed cost is
  0 (compare with a small epsilon — the hands rarely return the exact value), or the zone is inactive
  (scale 0 / zero extent). That is the only refusal.
- `ZoneCommandLog` decides the commit (`TryCommit`, using `PreviewHasEffect`) and discards a no-effect
  preview; `SpaceShapingSession.TryCommitPreview` keeps the one `Recompute`.
- Keep the bake untouched. `ApplyZone` = `PreviewZone` + `CommitPreview` is used by `PuzzleVerifier`,
  `PuzzleSolveWindow`, `PuzzleStartFrame`, `PuzzleShipScan`, `PuzzleZoneRun` and `PuzzleAnswerReplay`;
  `CommitPreview()` stays unconditional and void. Add `TryCommitPreview(out ZoneRefusal)` to the
  session for the controller (the decision lives in `ZoneCommandLog.TryCommit`): `NoEffect` discards the
  preview, adds no command, spends nothing; otherwise it commits and returns `None`. `PuzzleRun`
  forwards both.
- Append `ZoneRefusal.NoEffect` last (values are not persisted); `PuzzleLabPanel.RefusalText` gains a
  `NoEffect` line ("NO CHANGE").
- Exit (fast suite): a preview at the reference scale (fresh or committed region) is refused as
  `NoEffect`, spends nothing and adds no command; a zone over empty space and a zone over a fixed
  source both commit and spend their cost.

### U2 — the refusal path and its cue

- Controller (`SpaceShapingController.CommitScale`, `:145-153`): call `TryCommitPreview`; on `NoEffect`
  clear `wasScaling`, reset the preview clock, restore the committed run (`PushField`-style —
  `BeginScale` stopped the ships and cleared the prediction at `:129-141`), then
  `view.Refuse(ZoneRefusal.NoEffect)`.
- `PuzzleEditionState.OnRefused` (`:123-130`) plays for `OutOfEntropy` **and** `NoEffect` behind the one
  cooldown. No source pulse: an anchor pinch is accepted, and its locked marker (anchors U2) is the
  feedback.
- Docs: [the cube](../../design/systems/cube.md) §Feedback says empty space and anchors warp and spend,
  a planet only scales when its centre is inside the cube, and a no-change pinch is refused.
- Exit: headset cases below; no console errors from the refusal path.

### U3 — start frames, all movable jobs

- `PuzzleStartFrame.Accepts` requires `CoversScalable` on the resting zone: a movable job's first pinch
  must wrap a scalable body, so the first lesson is a body, not a metric nudge (a metric-only pinch is
  legal mid-run, but not as the opening move). `Place` still returns `preferred` when no candidate
  accepts.
- `SpaceZone.CoversScalable(SourceSpec[])` is true when any non-fixed source has
  `zone.InsideFactor(source.Home) > 0`; the bake's inputs are the authored homes. The centre-only sun
  is still a scalable body. It is used only here.
- `PuzzleStartFrameCheck.CheckMovable` rejects a frame with no scalable source **before**
  `AtPlacedSpot`, so the failure names the cause; `AtPlacedSpot` passes the same rule into `Place` so
  expected and shipped agree. When `settings` is null (test-only validator path) still run the coverage
  check, building specs from `Home`/`FixedMass`; skip the placement comparison, which needs
  solves-in-place.
- Re-place the six frames that cover no scalable body: 02_03, 02_04, 02_05, 02_06, 02_07, 02_09. Use
  `PuzzleStartFrame.Place` at the same size; a movable answer is field-wide
  (`PuzzleSolutionSearch.cs:43-60`; `TryFindAtFrame` is fixed-only `:24-41`), so no planet or answer
  changes. Do it with a one-off pass (an editor script or a small harness) that loads each asset and
  writes `frames[0].centre` and `answer.startDistance`; leave no script behind.
- 02_09 must keep its new centre at least 0.15 from the answer (`PuzzleJobContracts.cs:101`,
  `PuzzleJobValidator.cs:55-57`). Its first accepted `Place` candidate sits 0.30 away, so no walk or
  contract change was needed; if a later frame pass lands under 0.15, take the next accepted candidate
  and re-pin `MinStartDistance` only when none qualifies. 02_08 is `Pending` and outside `Enabled`;
  leave it unless its freelance reuse is rebaked.
- Exit: fast tests reject a no-effect frame and accept a covering one; `ShippedJobs_MeetTheContract`
  green with only the six frames and their answer distances edited; no planet or answer-zone change.

## Manual check (headset)

1. Pinching empty space spends and warps the lattice; when a ship crosses the zone the preview path
   changes (shorter or slower), and the bar shows the pending spend.
2. Pinching an anchored planet spends and warps the space around it; the anchor and its well do not
   move, and the marker reads as locked.
3. Scaling a planet anywhere in the field, including off the route, is accepted and changes its mass in
   the field.
4. Releasing a pinch without changing the region's scale is refused: no command, no spend, no launch.
5. After a refused no-change pinch the committed trajectories are back.
6. Undo after either outcome removes the previous real edit, not a phantom one.
7. A movable job starts on a frame covering a body; 02_09 still asks for a real move away from its
   answer.
8. Tuning: a metric-only edit reads as useful (lattice + path feedback) and its cost is fair; the
   no-change cue reads as guidance.

## Review (2026-11-29) — resolved

- **Session size:** `ZoneCommandLog.TryCommit` owns the refusal decision and the lookup helpers moved to
  `SpaceShapingSessionExtensions`; the session type is under 250 lines.
- **Controller size:** `PuzzleCommitFlow` owns the landing/refusal sequence; `CommitScale` only hands it
  the run, so the controller stays under 250 lines.
- **Check size:** `CheckMovable` delegates to `CheckCoverage`, `AtPlacedSpot`, `CheckEndpoint` and
  `CheckSolvesInPlace`.
- **Sun decision:** a scalable body counts, including the centre-only sun, so 01_04 keeps its frame.
  The message and comments say "body", and a sun-only frame passes in `PuzzleStartFrameTests`.
- **Null settings:** `AtPlacedSpot` is skipped without sim settings; `ShippedJobs` always passes them.
  A moved frame no longer fails a settings-less validation.
- **Plan wording:** U1 names `TryCommit`/`PreviewHasEffect`, not `PreviewCost`.
- **Tests:** `PinchRefusalTests` covers a centre-only source; `PuzzleStartFrameTests` covers a sun-only
  frame and a null-settings moved frame.
