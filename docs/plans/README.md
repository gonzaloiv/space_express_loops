# Plans — the board

What is being built: **Now → Next → Later**. Each plan's `**Status:**` line matches its row here.
Store release: €4, 6 Dec, 21 story jobs + 10 freelance at launch (10 more in the first update); scope
and schedule in [release](../design/release.md). Post-mortems in [lessons](../lessons.md).

## Now

- **Before the timing pass:** [script pass](in-progress/script-pass.md) — U1–U4 in: on-screen and
  spoken fixes, the thesis line cut, Jim's want (seat two), the Museum witness on 03_01; clips
  generated, the sheet mirror and the headset run left, then the star reactions decided.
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
- **30 Nov:** [freelance launch](in-progress/freelance-launch.md) — U2 done: all ten baked, enabled and
  listed; U4 in: `90_05` reseeded to 104 (edge sun, window 0.176), assets on `bake` to merge;
  90_04/90_09 lit cargo local (remote pending); next the headset pass
- **30 Nov:** [anchor look](in-progress/chapter-3-anchor-look.md) — anchored planets turn to stone
  (a grey version of their variant); the clamps are cut
- **30 Nov:** [board opens](in-progress/freelance-unlock.md) — U1–U2 in; push the two keys to the remote
  sheet before the next sync: a once-per-save console bulletin after the ending
- **1 Dec:** [late tally](in-progress/stake-late-tally.md) — U1–U2 in: the save counts each late
  delivery per job, the chapter line reads `· LATE n`, the three suites green; the sheet mirror and the
  headset check remain
- **1 Dec:** [stake pass](in-progress/stake-pass.md) — U2's exit-prompt label and U3's stars manual and
  line in; job 4's retune waits for the bake checkout
## Next

- **5 Dec:** timing pass, build, upload

## Later

- **After launch:** [freelance update](backlog/freelance-update.md) — `90_11`–`90_20`: cards, bakes,
  appended to chapter `90`; the two dark contracts (`90_13`, `90_17`)
- **After launch, with the update:** [dark systems](backlog/dark-systems.md) — sold-star variant:
  02_04 and 03_02 rebaked dark; the map marker; rebakes, no code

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
- **Entitlement on a store build** (plan closed 2026-11-30, [note](../../Assets/_Modules/Docs~/solutions/best-practices/meta-entitlement-gate.md)):
  owning account boots as before; airplane mode still starts; a sideloaded build on a non-owning
  account closes within 10 s; one entitlement line in logcat. Push `_Modules` before the parent.
- **Job 1 on the headset:** rebaked 2026-11-06 (seed 141) and never read on the headset.
- **Chapter 2 headset pass** (plans closed 2026-11-27 and 2026-11-30, [lessons](../lessons.md)):
  02_06 (seed 86) solves by a bend, time it; 02_09 (seed 183) reads as a bend, not a Clear; their
  suns at the band's edge read beside the system (else prefer the middle band in
  `PuzzleSunPlacementChoice.TryHome` and rebake); shared endpoints stack one ring per route
  (02_01, 02_04, 02_05, 02_09) without clutter; 02_01's Jim names the edge sun; every edge sun level
  with its planets and none an answer; the map cube over each system's centre with no jump on entry;
  the intros' `MaxScaleDelta = 0.5` (tighten to ~0.3 and rescan if they play hard); time the capstone
  (~3–4 min). Optional: count blockers on any ship's run for `Any` fleets and put 02_04/02_05 back to
  `MinBlockers = 1` if the shipped fields pass.
- **Story arc and job card on the headset** (closed 2026-11-26,
  [note](../solutions/narrative/story-arc.md)): new cards settle under 3 s, versions follow play order,
  the regenerated clips play.
- **Chapter 2 manual entries:** 02_04's repeats 02_01's "bend near the start" (02_04 is the movable
  fan-out: teach finding the shared start), and 02_03's ("Two ships, one budget…") still introduces
  fleets, which 02_01 now does.
- **The sheet mirror:** push every `Levels_en` and `Global_en` change since 2026-11-25 to the line
  spreadsheet before the next sync, or the sync overwrites them: the story-arc lines, the two fuel lines
  and job 1's manual entry, chapter 2's cards and lines, the wire (two lines dropped since 2026-11-25,
  22 keys), and the two freelance board bulletin lines.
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
