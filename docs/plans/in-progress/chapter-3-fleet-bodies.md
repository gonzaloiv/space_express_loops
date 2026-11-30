# Chapter 3 — fleet bodies

**Status:** now · space shaping · updated 2026-11-29 — anchors and repulsors in a **one-zone** fleet:
a two-pass fleet bake whose second pass scores the first pass's ships. The two-zone capstone is a
separate variation ([scope](#scope-one-zone)). Last of the four broken-body plans, after
[anchors](chapter-3-anchors.md) and [repulsors](chapter-3-repulsors.md); it can slip without blocking
the chapter's single-ship jobs.

**Bakes:** off the editor — the exit's Creator test and the body-fleet scan
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [chapter 3](chapter-3-jobs.md) ·
[pinch refusal](chapter-3-pinch-refusal.md)

## Depends on

- [Anchors](chapter-3-anchors.md): `PuzzleBrokenBodyChoice`, `PuzzleBrief.Anchors`,
  `PuzzleSeed.anchors`, the `PuzzleSource` marking and the look flag. Remove the anchors plan's fleet
  gate (`Anchors > 0` fails as unsupported) here.
- [Repulsors](chapter-3-repulsors.md): `PuzzleSource.pushes`, `SourceSpec.Pushes` (including
  `SourceSpec.Scaled`), `SpaceShapingSession.Pushes`, `RepulsorReach` and `RequiresPushes`. U2 is
  gated on that plan landing.
- The anchors/repulsors validator rules must be fleet-aware: they check **all stored ships**, not
  `puzzle.origin`/`destination` only (`PuzzleJobValidator.CheckSources`). The one-zone body-fleet
  test fails without that.

## Scope: one zone

The fleet path is single-zone end to end: `PuzzleMultiShipBake` sets `puzzle.zones = 1` and verifies
one zone, `PuzzleMultiShipProbe` probes one zone per candidate, `PuzzleMultiShipResult` holds one
`PuzzleZone`, and `PuzzleFleetSolution` re-solves one zone. The design's capstone 3-6 is **two zones**
([jobs](../../design/jobs.md#the-run--the-mechanics)); a two-zone fleet is a worthwhile variation — it
lets one zone serve the anchor's ships and another the repulsor's — but it is its own plan
(`chapter-3-fleet-two-zone`: zone-pair beam, union of rescues, multi-zone result/answer and re-solve),
not this one. Until that plan lands, 3-6 ships at one zone (update `jobs.md`/`chapters.md` in
[chapter 3](chapter-3-jobs.md)) or waits. Do not bake a one-zone field against a two-zone contract:
`PuzzleJobValidator.CheckBrief` fails `zones 1, expected 2`. Until the two-zone plan lands,
`PuzzleMultiShipSearch.Prepare` rejects `brief.Zones > 1` as `UnsupportedBrief` instead of silently
baking one zone.

## Why two passes

A fleet's ships are chosen after the field is built, but anchors sit on the chosen runs and repulsors
beside them. So the first pass probes the pristine field and picks the ships; the bodies are then
marked for those runs, and the second pass checks that one zone still rescues **those** ships. The
second pass is needed only for a body brief; a body-free fleet keeps today's single pass.

## Units

### U1 — the two-pass bake

- **Gate the pass.** `PuzzleMultiShipSearch.Run` is the only fleet entry (the batch, the scanner and
  `PuzzleMultiShipBake.Bake` all use it). Take the two-pass path only when
  `brief.Anchors + brief.Pushes > 0`; otherwise return today's probe unchanged. The fleet probe is
  most of a scan's cost, so a body-free fleet must not pay a second pass.
- **First pass and ships.** Probe the pristine field. Lift the private `PuzzleMultiShipBake.Select`
  to a public `PuzzleShipRescueExtensions.SelectShips(rescued, fleet, brief)` and select there;
  reject a ship set that does not match `brief.Ships` or `brief.Relation` (today's `Select`
  guarantees the relation).
- **Mark bodies on a copy.** `FleetField.WithBodies(...)` clones `Sources` (the array clone already
  carries `fixedMass`/`pushes`; no field-by-field copy) and runs `PuzzleBrokenBodyChoice` on the
  chosen runs. If the helper cannot place `brief.Anchors` + `brief.Pushes`, fail the seed; never ship
  fewer bodies than the contract pins.
- **Second pass scores only the chosen ships.** Give `PuzzleMultiShipProbe` an optional ship list and
  make `PuzzleShipScan` filter **both** its start cache and its per-zone pair loop to those pairs
  (map each `PuzzleShip` to its two source indices once). The first pass keeps the plateau; the
  chosen-ship confirmation accepts a zone that rescues all chosen, since the plateau was proven on the
  pristine field. Without the cache filter the pass still simulates every ordered pair, and the
  "handful of pairs" claim is false.
- **Carry the ships back.** Add `PuzzleShip[] Ships` to `FleetZoneResult` (the plain probe leaves it
  empty). `PuzzleMultiShipBake.ConfirmZone` uses `found.Ships` when set and selects only when it is
  empty. It applies the **same** body helper to `field` before `Variant` clones it, so the shipped
  field is the one the second pass scored; a fast test compares `result.Puzzle.sources` with the
  second-pass snapshot.
- Keep both passes on the worker (`PuzzleSeedBatch`/`FleetSearchRun`); do not add a main-thread
  search.
- Exit:
  - fast: a body-free brief takes one pass;
  - fast: the second pass rejects a zone that rescues other pairs but not the chosen ships
    (`PuzzleShipScan.Rescues` is the seam);
  - fast: body marking is deterministic, and the shipped `PuzzleData` bodies match the second-pass
    snapshot;
  - fast: a `found.Ships` set that misses `brief.Ships` or `brief.Relation` is rejected;
  - Creator `[Explicit]`: one seed with `Ships > 1` and `Anchors > 0` bakes through the two-pass path;
    assert `Baked`, the ship count, the body counts, and `PuzzleShipScan.Rescues` for the stored ships.

### U2 — repulsors in the fleet search

- **Where the tie goes.** The repulsor rule ("accept only an answer that covers a pushed body") is a
  role rule; put it where the fleet decides role — `PuzzleMultiShipBake.Reject` and
  `PuzzleFleetSolution.Search.TryZone` — sharing one predicate with the single-ship
  `PuzzleSolutionSearch` (`RequiresPushes`). Do not put it in `PuzzleMultiShipProbe`: the probe is
  role-agnostic by design and has no variant to classify.
- **The capstone is exempt.** 3-6 asks `Any` ([jobs](../../design/jobs.md#the-run--the-mechanics),
  [chapter 3](chapter-3-jobs.md)), and `Any` is the repulsor tie's exception, so no capstone scan or
  `ShippedJobs_MeetTheContract` proves the tie. Cover it with a fast fixture instead: a hand-built
  `Clear` fleet with a `pushes` source and an answer that misses the pushed body.
- Exit: fast tests — the shared predicate rejects a zone that misses every `pushes` source, and
  `PuzzleFleetSolution.TryFind` rejects the hand-built `Clear` fleet's only answer. `Reject` calls the
  same predicate, so the bake path has no separate branch to test.

## Manual check (headset)

1. A one-zone body fleet (the Creator test field, or 3-6 if it ships at one zone) reads the anchor and
   the repulsor before the first launch.
2. The anchor sits on a chosen ship's line and is not an endpoint; the repulsor is off every chosen
   line.
3. The shipped field's bodies are the ones the second pass scored (no body appears only in `Confirm`).
4. Every chosen ship — three in the capstone — is rescued by the shipped answer, and the ships are the
   ones the second pass proved, not the first pass's unmarked runs.
5. A body-free fleet still bakes and plays with no bodies (chapter 2 regression, one pass).
6. A pooled planet that was an anchor or repulsor looks normal in the next job.
7. Frame rate holds with both bodies and three ships.
8. The two-zone capstone is checked only after `chapter-3-fleet-two-zone`; if that plan slips, 3-6
   ships at one zone and `jobs.md`/`chapters.md` say so.
9. Record the body counts and `PushReachFactor` the scan needed, and decide whether two zones earn
   their search cost.

## Implementation (2026-11-29)

- Two-pass core is in: the fleet gate accepts anchors/pushes and rejects `Zones > 1`;
  `PuzzleShipRescueExtensions.SelectShips`; `FleetField.WithBodies`; the chosen-ship
  `PuzzleShipScan` cache/pair filter; `FleetZoneResult.Ships`/`Status`; confirm-time body marking; the
  fleet repulsor tie in `PuzzleMultiShipBake.Reject` and `PuzzleFleetSolution.TryFind`.
- Fast coverage passes: rescue selection, `WithBodies` determinism, chosen-ship filter, body-brief
  preparation, multi-zone rejection, invalid `found.Ships`, the repulsor push predicate, and the
  body-free fleet bake.
- Added after the review: `PuzzleSourceCheck.OnChord` now checks every stored ship (not ship 0);
  `BodyBrief_RunsASecondPass` covers the one-pass gate; `BodyMarking_ShippedFieldMatchesTheSnapshot`
  locks the shared body helper; `SunOnChord_ChecksEveryShip` covers the fleet sun.
- 30 Nov review fixes: `ConfirmZone` recomputes `PuzzleCubeRange` after marking bodies;
  `PuzzleBrokenBodyChoice.MarkBodies` owns the shared scalable-source guard; the scan's run list moved
  to `PuzzleShipRuns` so `PuzzleShipScan` is 198 lines. The body field now builds its own range from
  the marked sources, so the second pass and the shipped field agree.
- Fixed 2026-11-30: the body-aware anchor choice (`PuzzleMultiShipSearch.FindBody` plus the anchor
  rank in `FleetBodyPass`) tries each eligible anchor and keeps the set whose runs still rescue; 03_06
  seed 9 bakes the full 3-ship anchor + repulsor capstone. The Creator exit has a body fleet, and the
  fleet `Any` tie fixture is
  `PuzzleClearFleetTests.TryFind_ClearFleet_OnlyAnswerMissesThePusher_ReturnsFalse`. The plan stays open
  for the release wiring, not the bake.

## Review (2026-11-29)

**Verdict:** the two-pass plumbing is sound and the fast paths pass; the plan is correctly open with
no body fleet baked end to end and no end-to-end fleet repulsor fixture.

- **Open — no body fleet bakes.** `RunBodies` is wired (`PuzzleMultiShipSearch.cs:87-101`), but the
  Creator exit has no seed: seed 13 with anchors ends `NoSolution` (Implementation above); repulsor-only
  is unproven too. Next is the plan's own option — a pinned or crafted body field, or a body-aware
  run/anchor choice — not a tune of the second pass.
- **Missing — the U2 fleet tie test.** `PuzzleFleetSolution.TryZone` (`PuzzleFleetSolution.cs:126-128`)
  and `PuzzleMultiShipBake.Reject` (`PuzzleMultiShipBake.cs:95-97`) enforce `ChangesPushes`, but only
  the predicate is tested (`PuzzleRepulsorCheckTests.cs:87`); no fast fixture drives
  `PuzzleFleetSolution.TryFind` over a hand-built `Clear` fleet whose only answer misses the pusher, as
  the exit asks.
- **Partly fixed — shipped bodies vs the second pass.** `ConfirmZone` re-marks `field.sources`
  (`PuzzleMultiShipBake.cs:31-34`); `BodyMarking_ShippedFieldMatchesTheSnapshot` now proves the shared
  helper marks the shipped field identically to the snapshot. The end-to-end
  `result.Puzzle.sources` check still waits on the Creator body bake.
- **Fixed — the one-pass gate.** `Run` returns the pristine probe when `Anchors + Pushes == 0`
  (`PuzzleMultiShipSearch.cs:79-84`); `BodyBrief_RunsASecondPass` now asserts a body-free brief has no
  body ships and an anchored brief picks them.
- **Fixed — the result constructor.** `Ships`/`Status` travel in `FleetBodyPass`
  (`FleetZoneResult.cs:7-43`), keeping the constructor at five parameters.
- **Fixed — the sun is judged on every ship.** `PuzzleSourceCheck.OnChord` (`PuzzleSourceCheck.cs:88-107`)
  now iterates `puzzle.ships`; `SunOnChord_ChecksEveryShip` covers a chord through ship two.

## Review (2026-11-30) — new findings

Fixed in this pass; the older open items (a baked body fleet, the fleet repulsor fixture) remain.

- **Fixed — the fleet cube range counts anchors.** `ConfirmZone` now calls
  `PuzzleCubeRange.Apply(field, brief)` after `MarkBodies` (`PuzzleMultiShipBake.cs:36-38`);
  `ConfirmZone_RecomputesTheCubeRangeAfterAnchors` asserts a 0.2-scale anchor cannot leave the cube
  above 0.2.
- **Fixed — the scalable-planet guard is shared.** `PuzzleBrokenBodyChoice.MarkBodies` checks
  `HasScalableSource` against every chosen run (`PuzzleBrokenBodyChoice.cs:162-200`), and
  `PuzzleFieldBake` now calls that helper; `WithBodies_NoScalablePlanet_IsRejected` covers the fleet
  path.
- **Fixed — `PuzzleShipScan` is under the type limit.** The run list moved to `PuzzleShipRuns`
  (`PuzzleShipRuns.cs:1-82`); `PuzzleShipScan` is 198 lines, with the cache and pair loop reading the
  shared run list.

## Review of the fixes (2026-11-30)

Both follow-ups are fixed.

- **Fixed — the second pass searches the body field's range.** `FleetField.WithBodies` now rebuilds
  the range from the marked sources through `PuzzleCubeRange.Range(sources, brief, out min, out max)`
  (`FleetField.cs:55-68`), including the `CentredGrown` floor. The second pass and `ConfirmZone`'s
  reapply use one range; `WithBodies_NarrowsTheCubeRangeBeforeTheProbe` asserts a 0.2-scale anchor
  cannot leave the body field's `CubeSizeMax` above 0.2.
- **Fixed — the scalable-source guard stops at the first endpoint.** `HasScalableSource` breaks as
  soon as a chosen run owns the candidate (`PuzzleBrokenBodyChoice.cs:177-200`).

## Resolution (2026-11-30)

- **Body fleet:** the body-aware anchor choice tries the eligible anchors; 03_06 seed 9 bakes (1/20,
  window 0.196, scale 0.40, start 0.364). The Creator exit now has a body fleet.
- **Fleet tie fixture:** `TryFind_ClearFleet_OnlyAnswerMissesThePusher_ReturnsFalse` passes, and
  `FleetFieldTests.WithBodies_AnchorRankPicksTheNextEligibleAnchor` covers the rank plumbing.
