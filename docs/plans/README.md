# Plans — the board

What is being built: **Now → Next → Later**. Each plan's `**Status:**` line matches its row here.
Store release: €4, 6 Dec, 21 story jobs + 10 freelance at launch (10 more in the first update); scope
and schedule in [release](../design/release.md). Post-mortems in [lessons](../lessons.md).

## Now

- **27 Nov:** [chapter 2 playtest fixes](in-progress/chapter-2-playtest.md) — code, lines and docs in;
  the Interchange prefab wiring, the 02_01 clip and the test runs remain
- **27 Nov:** [chapter 2 rebakes](in-progress/chapter-2-rebakes.md) — 02_09 as a bend, 02_06
  solvable; starting with the answer backfill and the 02_09 replay
- **29 Nov:** [map arc](in-progress/chapter-3-map-arc.md) — chapter systems on an arc around the seat,
  so every job stays in reach; `ArcSpacing = 1` keeps today's spacing
- **29 Nov:** [anchors](in-progress/chapter-3-anchors.md) — single-ship anchored planets; pinch
  refusal runs in parallel
- **29 Nov:** [pinch refusal](in-progress/chapter-3-pinch-refusal.md) — organic pinches; only a
  no-change pinch is refused, and movable jobs open on a scalable body
- **29 Nov:** [repulsors](in-progress/chapter-3-repulsors.md) — single-ship repulsors end to end; the
  1 Dec gate, and chapter 3 ships anchors only if it fails
- **29 Nov:** [fleet bodies](in-progress/chapter-3-fleet-bodies.md) — anchors and repulsors in a
  one-zone fleet; two-pass bake for the capstone
- **30 Nov:** [chapter 3 jobs](in-progress/chapter-3-jobs.md) — **first: the headset test**; all six baked
  (3-6 at seed 9), the five-job build wired; then 03_06 listed, the clips and the ending
- **30 Nov:** [freelance track](in-progress/freelance-track.md) — U1–U3 in: the post-story selector, the
  composed map and the focus seam; the three fast suites green; the headset checks wait for the jobs
- **30 Nov:** [freelance jobs](in-progress/freelance-jobs.md) — U1–U2 done: 20 rows, empty chapter, exit
  prompt, contract test and launch card keys; the rest moved to the two plans below
- **30 Nov:** [freelance launch](in-progress/freelance-launch.md) — U1 keys in the remote sheet; bake,
  list and wire `90_01`–`90_10` (fleets first), then the headset pass
- **30 Nov:** [anchor look](in-progress/chapter-3-anchor-look.md) — clamps instead of a ring, in the
  planet body's own material
- **30 Nov:** [entitlement check](in-progress/release-entitlement.md) — the reusable gate; U1 in, then
  the prefab in `Game.unity` and the store-build check
## Next

- **After freelance:** [dark systems](backlog/dark-systems.md) — sold-star variant: 02_04 and 03_02
  rebaked dark; the map marker; rebakes, no code
- **5 Dec:** timing pass, build, upload

## Later

- **After launch:** [freelance update](backlog/freelance-update.md) — `90_11`–`90_20`: cards, bakes,
  appended to chapter `90`

- Ideas (not plans): [docs/ideas](../ideas/README.md).

## Archive

Plans parked for after the release, kept so they are not lost (`archive/`).

- [Boot on one line](archive/boot-one-line.md) — the console boot on one text, not one object per line.

## Open tails

One line each: what is left and where it lands.

- **Field wells** (on in `Puzzle.prefab`): describe them in [the cube](../design/systems/cube.md)
  §Feedback; decide whether `LatticeWells` keeps its toggle; `LatticeMeshBuilder.SamplesPerLine` back
  from 48 to 32.
- **Endpoint rings** (one small ring under every endpoint): describe them in
  [the cube](../design/systems/cube.md) §Feedback; delete the unused `OpenRing.asset` (nothing
  references it).
- **Job 1 and 02_06 on the headset:** job 1 was rebaked 2026-11-06 (seed 141) and never read on the
  headset. 02_06 (the three-ship job, formerly 02_04) is the only chapter 2 job with no contract, so no check covers it, and the shipped
  re-solve found no zone that rescues all three ships under today's physics; the headset pass
  (2026-11-27) confirmed it cannot be solved. Its rebake is
  [chapter 2 rebakes](in-progress/chapter-2-rebakes.md) U3.
- **Chapter 2 headset pass** (plans closed 2026-11-27, [lessons](../lessons.md)): every edge sun level
  with its planets and none an answer; the map cube over each system's centre with no jump on entry;
  the intros' `MaxScaleDelta = 0.5` (tighten to ~0.3 and rescan if they play hard); time the capstone
  (~3–4 min). Optional: count blockers on any ship's run for `Any` fleets and put 02_04/02_05 back to
  `MinBlockers = 1` if the shipped fields pass.
- **Story arc and job card on the headset** (closed 2026-11-26,
  [note](../solutions/narrative/story-arc.md)): new cards settle under 3 s, versions follow play order,
  the regenerated clips play.
- **Chapter 2 clips:** one is missing, `level_02_02_init_02`; regenerate it with the `Downloader - OS`
  batch (the other 24 new clips are in, renamed with the ids on 2026-11-26).
- **Chapter 2 manual entries:** 02_04's repeats 02_01's "bend near the start" (02_04 is the movable
  fan-out: teach finding the shared start), and 02_03's ("Two ships, one budget…") still introduces
  fleets, which 02_01 now does.
- **The sheet mirror:** push every `Levels_en` and `Global_en` change since 2026-11-25 to the line
  spreadsheet before the next sync, or the sync overwrites them: the story-arc lines, the two fuel lines
  and job 1's manual entry, chapter 2's cards and lines, and the wire (two lines dropped since 2026-11-25, 22 keys).
- **Jim's repeats (optional):** cut intro lines that say what the card shows; each cut deletes a
  clip and its downloader key. Keep 2-6's `init_02` (which ship carries what).

## Conventions

- Status line: `**Status:** <now|next|later|archived> · <space shaping|universe|presentation|flow> · updated
  <yyyy-mm-dd> — <summary>`.
- Names: plans that serve one goal share a prefix, `<group>-<part>.md` ([AGENTS](../../AGENTS.md#plans-are-a-morning)).
- Folders: `now` → `in-progress/`; `next`/`later` → `backlog/`; `archived` → `archive/` (parked for
  later, not closed). **Only the user closes a plan.**
  When they say to close it, follow [AGENTS](../../AGENTS.md) (post-mortem in lessons, then delete).
  Run `docs/check.ps1` after moving files.
