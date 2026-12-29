# Freelance — the first update's ten

**Status:** next · space shaping · updated 2026-12-29 — paused: baked; waiting on the ten card texts
(U1), then list (U2) and playtest (U3). U0 in (the dark pair and the two body briefs are
on their rows) and all ten are baked (`d9a31f79`): `90_11` 200, `90_12` 86, `90_13` 98, `90_14` 65,
`90_15` 0, `90_16` 96, `90_17` 145, `90_18` 197, `90_19` 17, `90_20` 47. U1's card pairs and the
chapter listing remain. `90_13` stays a fleet; the gate checks each trait apart, so it opens after
chapter 2 with a dark 02_05 or after chapter 3 with only 03_02 dark. No runtime code and no layout
change.

**Bakes:** the ten are baked (off the editor, 2026-12-02); any U3 rebake runs off the editor
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [freelance board](../../solutions/flow/freelance-board.md) ·
[release](../../design/release.md)

## Goal

The same freelance system grows from ten to twenty contracts in the first update. A save that played
the first ten keeps its stars.

## Decisions

- **The two dark slots ship here (moved from launch, 2026-11-30):** `90_13` (two-ship Curve fleet)
  and `90_17` (single), apart and not in a row. Each gets `HasSun = false`, `SunRule = Any` (a
  sunless row fails every other rule), and one extra planet (`PlanetCount` 13 and 15); leave the
  placement and chord fields alone. They ship in the same update as the story's dark jobs
  ([dark systems](../../solutions/bake/dark-systems.md) U1–U2), so the sold star is one beat. Their cargo lines use
  the sold-star joke: the lit pair `90_04` / `90_09` say "star included" (Slightly Used Stars Ltd.), and
  02_05's manual line reads "The star was sold separately." `90_13` stays a two-ship fleet
  (decided 2026-12-01). The gate checks its two traits apart: two ships (chapter 2) and sunless (the
  first dark story job). So it opens after chapter 2 with a dark 02_05, or after chapter 3 if only
  03_02 is dark.
- A player who finished the story before the update will not replay 02_05 / 03_02, so the card line
  carries the joke for them.
- **Broken bodies in freelance (2026-12-01).** None of the launch ten use chapter 3's anchors or
  repulsors. Convert two or three of this update's rows to body briefs: they are new puzzles from
  mechanics the player already knows, for bake time only. What bakes, from chapter 3
  ([broken bodies](../../solutions/bake/broken-bodies.md)): single-ship anchors on the chord bake
  easily; a repulsor needs **one zone** (`PushesNeedOneZone`) and is field-sensitive, so scan more
  seeds; a body fleet bakes only through the body-aware anchor choice and costs ~150 s CPU a seed.
  Start with the singles (`90_11` takes a repulsor as a Clear, like 03_03; `90_12` an anchor), and
  keep the dark `90_13` / `90_17` sunless rather than adding bodies to them.
- **The board opens early** ([freelance board](../../solutions/flow/freelance-board.md)), so each contract opens
  after the story chapter that first covers it: the body contracts (`90_11`, `90_12`) after chapter 3,
  the fleets (`90_13`–`90_16`, `90_18`–`90_20`) after chapter 2 (the first two- and three-ship story
  jobs), and the dark ones (`90_13`, `90_17`) after the first dark story job too. The gate reads all of
  this from the baked job, so this update still needs no code. The dark pair stays shut until a story
  job goes dark, so ship this with [dark systems](../../solutions/bake/dark-systems.md).

## Units

### U0 — the rows (before the first scan) — done 2026-12-01

The four rows in `PuzzleFreelanceContracts` now carry this brief; `PuzzleFreelanceContractTests` pins
the dark and body fields (Creator suite, not yet run):

- **`90_13` and `90_17` go dark:** set `HasSun = false` and `SunRule = PuzzleSunRule.Any`. Add one
  planet each, so `PlanetCount` goes from 12 to 13 and from 14 to 15. Leave `SunPlacement` and
  `SunOnChord` alone, since nothing checks them once there is no sun.
- **`90_11` takes a repulsor** (`Pushes = 1`). Mirror 03_03:
  - Move the sun from `Centre` to `OffCorridor`. A centred sun with Clear could not meet
    `NoSunAnswer` at a fair window (90_03's best of 200 seeds was 0.055).
  - Set `MinRoutes = 1`.
  - Scan first without `MinScaleDelta`. A repulsor field is sensitive, so put the 0.35 floor back only
    if it still passes widely.
  - Keep `Zones = 1`: a repulsor bakes only at one zone.
- **`90_12` takes an anchor** (`Anchors = 1`). It was the only body brief at two zones; every
  chapter-3 anchor shipped at one zone. If the scan finds no pass, drop it to one zone rather than
  removing the anchor. **Baked 2026-12-02** at one zone as a Curve, with a centred sun, a Cluster
  field and a 0.15 scale floor (seed 86, window 0.427).
- Exit: the contract-table test and the fast suite are green; the four rows are still `Pending`.

### U1 — the cards

- Ten client and cargo pairs, `level_90_11`…`_20` `_init_client` / `_init_cargo`, in the release's
  voice. The dark `90_13` / `90_17` cargo lines say the star was sold (echoing `90_04` / `90_09`'s
  "star included" and 02_05's "The star was sold separately."). Write them on the remote sheet first,
  then pull. Author no intro, manual, complete or fail keys.
- No test edit: `PuzzleFreelanceKeyTests` already takes its ids from `Chapters/90.asset`, so it checks
  the new ten as soon as U2 lists them (the story-key absence checks cover them too).
- Exit: the fast `PuzzleFreelanceKeyTests` is green after a pull (it still checks only the ten until U2
  lists the twenty).

### U2 — list the ten

- The scans, bakes and first two commits are done (all ten baked at the seeds above; assets on `bake`
  (`d9a31f79`) and back on `our-space` (`8bb4c762`)). Only the third commit remains: clear `Pending` on
  the ten rows in `PuzzleFreelanceContracts.cs` and list the ten job assets in `Chapters/90.asset` in
  play order (`90_11`…`_20`), in one commit. Land it after U1's pull: the fast `PuzzleFreelanceKeyTests`
  checks the listed slots' card keys, and `PuzzleJobChapterTests` requires every enabled row listed.
- Exit: `Chapters/90.asset` lists twenty in play order; `PuzzleFreelanceKeyTests` (fast) and the Creator
  suite's `ShippedJobs_MeetTheContract`, `PuzzleJobChapterTests` and `PuzzleFreelanceContractTests` are
  green (run the Creator suite deliberately, per AGENTS).
- 2026-12-02: `90_19` passed no seed in 200 (196 NoSolution) as a three-ship Converge Clear on a
  Cluster with a blocker. Retuned to `Mechanism = Any`, `MinBlockers = 0`, `Spiral`, still three
  converging ships; it passed at seed 17 (window 0.296).
- 2026-12-02: the ten are baked at the seeds in the status line. The assets are on `bake` (`d9a31f79`)
  and back on `our-space` (`8bb4c762`). The third commit (clear `Pending` and list in
  `Chapters/90.asset`) waits on U1's card pairs.

### U3 — headset pass

- Play each new slot and rebake the ones that are not fun or fair. From the bake review
  (2026-12-02): `90_13` (window 0.558) and `90_12` (0.427) may play easy; `90_17` (0.121) is the
  narrowest; `90_18`'s start distance (0.151) sits at the 0.15 floor.
- Check that a save with the launch ten solved keeps its stars, and that the pulse moves to `90_11`.
- With the early board: a save mid-story sees the new ten locked until their chapters are passed.
- Decide (2026-12-02): if freelance plays easy, add difficulty through the dials (scramble:
  `MinScaleDelta` 0.35 → ~0.45 and `MinStartDistance`; more planets; depth), not the budget. A
  tighter freelance budget only moves the star bar: the bake sets the budget to 3× the answer's spend
  and the star bands are fractions of it (0.4 and 2/3), so at 2.5× the 3-star notch would sit at
  exactly the bake's answer ([core loop](../../design/core-loop.md) §3,
  [jobs](../../design/jobs.md) §The ramp). Only if the dials are not enough: scale the stored
  freelance budgets and grade the stars against the bake's answer instead of the budget (a grading
  change, no rebake).

## Implementation review (2026-12-01)

U0 is in code and the key test covers the slots the chapter lists (ten today); the bakes are done,
while the ten card pairs and the listing (U1–U2) are not started, and chapter `90` still lists ten. Review
applied 2026-12-01: the key-test bug is fixed and `90_13` is decided; sheet work and the listing remain.

### Bugs

- **The key test turns the fast suite red now.** `PuzzleFreelanceKeyTests.FreelanceCards_HaveClientCargoAndTitle`
  loops to twenty, but `Levels_en` has no `level_90_11`…`_20` keys until U1's sheet pull, and this test
  lives in the fast `DigitalLove.Game.SpaceShaping.Tests.EditMode` suite: the default pass stays red
  through launch week. Fix: loop over the ten until U1 lands (or derive the count from the slots
  listed in `Chapters/90.asset`), and raise it to twenty with the pull.
  **Fixed 2026-12-01:** the test takes its ids from `Chapters/90.asset`; it checks the launch ten now
  and the twenty once U2 appends them.
- **`90_13` needs 02_05 dark, not "the first dark story job".** `BoardGate.Covers` asks one story job
  to hold every trait, so the two-ship dark `90_13` needs a dark story job with two ships: only 02_05.
  If [dark systems](../../solutions/bake/dark-systems.md) U1 keeps 02_05 lit (that plan allows it), `90_13` never opens,
  while `90_17` would still open on 03_02. Decide: ship `90_13` only with a dark 02_05, or make `90_13`
  a single. **Superseded 2026-12-01:** `BoardGate` now checks each trait apart, so `90_13` no longer
  hangs on 02_05: it opens after chapter 2 with a dark 02_05, else after chapter 3. The earlier decision
  read: keep the fleet and require dark 02_05; if 02_05 cannot bake dark,
  `90_13` stays shut.

### Follow-ups

- **The gate reads the baked asset, not the contract.** Verified 2026-12-28: `Job_02_05_Puzzle.asset`
  is baked sunless with two ships (`centreOnly: 0` on every source, 2 ships) and `Job_03_02_Puzzle.asset`
  is baked sunless with an anchor, so once the dark pair is listed it opens after chapter 2 on a fresh
  save.
- **The dark cargo lines** for `90_13` / `90_17` ("…star sold separately", echoing `90_09` / `90_04`'s
  "star included") are not in `Levels_en` yet; write them with U1's ten.

Verified fine: the four U0 rows match the plan (`90_11` repulsor at one zone with an edge sun and one
route, `90_12` anchor, the dark pair with `Any` and one extra planet); `PuzzleFreelanceContractTests`
pins them; `90_11` meets `PushesNeedOneZone`; `BoardGate` gates bodies, ships and the sold star from
the baked job; three-ship story jobs exist in chapter 2 (02_07, 02_09), so the three-ship jobs
(`90_15`, `90_16`, `90_18`–`90_20`) open after chapter 2 (`90_17` is a single, gated only by the dark
story job); chapter `90` lists the launch ten.
