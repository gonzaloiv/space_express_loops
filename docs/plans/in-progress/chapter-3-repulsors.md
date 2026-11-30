# Chapter 3 — repulsors

**Status:** now · space shaping · updated 2026-11-29 — single-ship repulsors end to end (sim,
lattice, look, role, search tie, validator); this plan is the 1 Dec gate. Extends
[anchors](chapter-3-anchors.md) (`PuzzleBrokenBodyChoice` and the look struct). Fleets are
[fleet bodies](chapter-3-fleet-bodies.md).

**Bakes:** off the editor — the exit's Creator tests bake fields
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) ·
[chapters](../../design/chapters.md#chapter-3--broken-bodies-store-release) ·
[chapter 3](chapter-3-jobs.md) · [the cube](../../design/systems/cube.md)

## Goal

**Repulsor:** pushes instead of pulling; shrinking it opens a gap, growing it shoves a ship aside.

## Depends on

[Anchors](chapter-3-anchors.md) U1–U2: `PuzzleBrokenBodyChoice` (this plan extends its choice),
`FieldPlanetLook` (this plan adds a flag), `NodeBody`'s anchor/push mark lists, and the `!brief.IsMulti`
guard in `PuzzleFieldBake.Apply`.

## Gate (1 Dec)

A repulsor job must bake through the new knob, classify `Clear`, draw its bump before the first pinch
in the Play-mode preview, and read as a shrink/grow on device. If that does not hold, chapter 3 ships with
anchored jobs only, using **more anchors per job** for variety, and repulsors move to an update. Not a
second sun: one sun is assumed across the validator (`SunIndex`, `CheckSources`' planet count) and the
field (`FieldPlanetSet` holds one `sunPlanet`), so two suns would be a third feature.

## Units

### U1 — data, sim and lattice

- **Data and sim.** Add a `Pushes` count to `PuzzleJobContract`, `CreateSeed`, `PuzzleSeed` and
  `PuzzleBrief.From`, and `pushes` to `PuzzleSource`. Copy it at every hop: `SourceSpecs.From`,
  `SourceSpec` and `SourceSpec.Scaled` (which rebuilds the field on every zone edit; a missed copy
  turns the repulsor attractive mid-job). `PuzzleSourceBridge` needs no change: mark pushes on
  `puzzle.sources` after `TryPick` and `AddSun` — `PuzzleSunSources.WithSun` prepends the sun at index
  0, so a pre-sun index is off by one — and only when `!brief.IsMulti`, or
  `PuzzleMultiShipSearch`'s pristine first pass is poisoned; a fleet `Pushes > 0` is unsupported
  until fleet bodies. `SpaceShapingSession.BuildField` builds a negative `Strength` from it;
  `SpacetimeField` already repels on a negative strength.
- **The lattice.** `WellPull.Toward` returns zero for `Strength <= 0` and `Sqrt`s it: use
  `|Strength|` for the depth and reverse the direction for a repulsor. Do not reuse the pull's
  `maxFraction * gap` cap — it is near zero at the surface, so a reversed push would be flattest
  where it should be strongest; cap a push by its distance (or an absolute depth) instead.
  `LatticeWells.changeOnly` draws `drawn − baseline`, so zero repulsors in the **baseline array
  after `sources.CopyTo(baseline)`** (both the at-rest and fresh-baseline writes), never in
  `BuildField` or the drawn copy; otherwise the repulsor shows no bump until the first pinch.
  `LatticeWells.Fill` reads `session.Pushes(i)`.
- **The look.** `SpaceShapingSession.Pushes(i)`; a push flag in `FieldPlanetLook` and a second marker
  in the anchor/push mark lists, same toggle/reset rule as anchors.
- Exit: fast tests — a ship flying past a repulsor is pushed (assert a miss/arrival change, not just a
  different vector); editing a repulsor's zone keeps the push (the `Scaled` copy); `WellPullTests`
  gains a negative-strength case and a near-surface push deeper than a far one; the bump draws
  before the first pinch in the Play-mode preview.

### U2 — choice, role and the search tie

- **Selection and reach.** Extend `PuzzleBrokenBodyChoice`: choose `Pushes` planets that are off the
  run's chord (distance > body radius × `PlanetBlockBandFactor`), **within** `RepulsorReach.Radius`
  of the run, not endpoints, the sun, or anchors; deterministic; marked in `Apply` with the anchors.
  Order candidates by distance to the chord (closest first, then source index): the annulus is thin
  and the innermost is the one likely to move the ship. A seed that cannot fill the annulus fails the
  bake; raise `PushReachFactor` before weakening "off the chord" — otherwise the repulsor becomes a
  chord blocker and teaches nothing. Define one
  `RepulsorReach.Radius(SourceSpec) = PushReachFactor × InitialScale × 0.5f` (plus a `PuzzleSource`
  overload for the validator); `PushReachFactor` is a constant on `RepulsorReach`, set to 3.5 from the
  seed read (the 2.5 annulus left no candidate; `PlanetBlockBandFactor = 2` makes the annulus
  1.5 × radius wide), shared by the bake and the validator and tuned by changing the constant —
  `CheckSources` has no sim settings to read a knob from. `PlanetBlockBandFactor` is `internal` on `PuzzleRunChoice`; move it to a public
  type or give `RepulsorReach` its own band rather than reaching an internal const.
- **The role.** `PuzzleSolutionClassifier` calls a shrink `Clear` for an obstacle from a crash or the
  chord, or a source near the path; a repulsor off the chord makes a miss. Add the repulsor rule in
  `Obstacles`: a `Pushes` source is an obstacle when the run chord or the start path passes within
  `RepulsorReach.Radius` (the chord is the primary measure). Do not use `NearAnyPath`'s
  `InitialScale * 0.5` body radius for repulsors. Keep the general `Curve` rule at the classifier (any
  grown source is a shove); the search tie below makes the repulsor the lesson.
- **The lesson is the pushed body.** Mark pushes before the zone search. For a contract with
  `Pushes > 0` and a non-`Any` mechanism, accept only a solution with **at least one** zone that
  *changes* a `pushes` source — `|zone.ToSpaceZone().FactorAt(home) − 1|` over the epsilon, not merely
  covering it (a no-op zone over the repulsor plus a real edit elsewhere would pass a coverage test).
  A multi-zone push job is rejected with `PushesNeedOneZone` here: the 8-wide beam, one best scale
  per centre and ordered by margin, can drop the repulsor's chain before the final check. Chain
  retention is its own follow-up. Carry a `RequiresPushes` flag from the original brief into
  `PuzzleSolutionContext` (the internal `any` copy in `PuzzleSolutionSelection` keeps it) and apply
  it in `PuzzleSolutionSearch` (`TrySelect`, `TryFindAtWidth`/`HasShorter`, `TryFindAtFrame`).
  `Create` needs the flag as an explicit argument: `TryFindAtWidth` builds its own context with
  `PuzzleMechanism.Any` and never sees the brief. `Any` is the exception, but its repulsor still has
  to be within reach. A seed whose only `Curve` is a normal planet is rejected, not baked as 3-4.
- **The validator.** `CheckSources`: `pushes` count matches `contract.Pushes`; a repulsor is not
  `fixedMass`, `centreOnly`, or an endpoint, is off every stored ship's chord by the same
  `PlanetBlockBandFactor × radius` measure the choice uses, within `RepulsorReach.Radius` of at
  least one chord ("run" here means origin→destination, as in the choice), and disjoint from
  anchors. At least one stored answer zone changes a `pushes` source (same factor test) unless
  `Mechanism == Any`. Checked by `ShippedJobs_MeetTheContract` too.
- Exit: fast tests — off-chord, in-reach selection is deterministic; a repulsor out of reach and an
  answer that misses the pushed body are rejected. Creator tests: a repulsor field baked through the
  contract/seed knob classifies `Clear` and its answer changes the repulsor; a `Curve` seed whose grown
  source is a normal planet is rejected. The gate is then read on device.

## Manual check (headset)

1. A repulsor reads as different (look and raised lattice) before the ship flies; the bump
   flattens as it shrinks.
2. Shrinking a repulsor opens the gap; growing one shoves the ship aside.
3. The repulsor jobs' answers edit the repulsor itself, not a neighbouring planet.
4. A pooled planet that was a repulsor looks normal in the next job.
5. Set `PushReachFactor` (the `RepulsorReach` constant) and the repulsor strength from the headset
   read; record the values.
6. Frame rate holds with a repulsor and an anchor in the field.

## Review (2026-11-29; last pass 2026-11-30)

**Verdict:** the implementation and test fixes are in; the Clear gate and the Curve guard are green.

- **Fixed — trajectory.** `RepulsorFieldTests.ShrinkingARepulsor_TurnsAFailedRunIntoAnArrival` shows a
  miss at full strength and an arrival after the repulsor is shrunk, not just a different acceleration.
- **Fixed — one-zone pushes.** A `Pushes` brief with `Zones > 1` is rejected as `PushesNeedOneZone`
  (`PuzzleFieldBake.cs:147`; `Bake_PushedMultiZone_ReportsOneZone`); `PuzzleBeamSearch.Choose` is split
  through `Eligible` and is under 25 lines.
- **Fixed — rest-of-look tests.** The authored `PushMark` renderer is enabled/disabled by spawn, and
  `WellPullTests` checks the drawn push stays negative while its baseline stays zero.
- **Fixed — annulus reporting.** `MarkBodies` reports `NoPushCandidate` for an unfillable annulus
  (`PuzzleFieldBake.cs:99-102`); `PushReachFactor` is 3.5.
- **Fixed — the Creator window statuses.** `PuzzleCreatorWindow` maps `NoPushCandidate` and
  `PushesNeedOneZone` to their own rejection messages.
- **Green — the Clear gate.** Pinned seed 38 bakes `Baked/Clear` with its pusher changed (1/1,
  2026-11-30).
- **Fixed — the Curve guard.** `Bake_PushedCurve_NeverAcceptsANormalPlanetOnlyCurve` now uses the
  project `SpaceShapingSettings.asset` and the shipped single-zone curved contracts, and asserts a
  role rejection (`WrongRoleRoute`/`NotCurved`/`NoSolution`) or a `Baked` answer that changes the
  pusher. Passed 1/1 (2026-11-30).
- **Fixed — validator parity.** `PuzzleRepulsorCheck` calls `ChangesPushes` once in `Check` (unless
  `Mechanism == Any`), so a two-pusher job needs one changed body, not every body. The two-pusher
  fast cases pass.



## Review of the fixes (2026-11-30)

The validator parity fix is right and its two-pusher cases cover it.

- **Fixed — the Curve guard is strict.** `Bake_PushedCurve_NeverAcceptsANormalPlanetOnlyCurve` accepts
  only `WrongRoleRoute`/`NotCurved`, or a `Baked` answer that changes the pusher; `NoSolution` and
  `NoPushCandidate` no longer count. It skips the `GrowOnly` tutorial and scans every eligible curved
  contract (4 baselines now) instead of returning after the first. It is inconclusive until 03_04 is
  pinned; that contract is the proof the review expects, through the tie and `ShippedJobs`.
- **Fixed — the settings coupling.** `SpaceShapingSettings.asset` is loaded inside the guard, not in
  `OneTimeSetUp`, so a moved asset fails only the Explicit guard.
