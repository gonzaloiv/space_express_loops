# Plans — the board

What is being built: **Now → Next → Later**. Each plan's `**Status:**` line matches its row here.
Store release: €4, 6 Dec, 21 story jobs + 10 freelance at launch (10 more in the first update); scope
and schedule in [release](../design/release.md). Post-mortems in [lessons](../lessons.md).

## Now

- **30 Nov:** [freelance track](in-progress/freelance-track.md) — U1–U3 in: the post-story selector, the
  composed map and the focus seam; the three fast suites green; the headset checks wait for the jobs
- **30 Nov:** [freelance jobs](in-progress/freelance-jobs.md) — U1–U2 done: 20 rows, empty chapter, exit
  prompt, contract test and launch card keys; the rest moved to the two plans below
- **30 Nov:** [freelance launch](in-progress/freelance-launch.md) — U2 done: all ten baked, enabled and
  listed; U4 in: `90_05` reseeded to 104 (edge sun, window 0.176), baked and merged;
  90_04/90_09 lit cargo local (remote pending); next the headset pass
- **30 Nov:** [board opens](in-progress/freelance-unlock.md) — U1–U2 in; push the two keys to the remote
  sheet before the next sync: a once-per-save console bulletin after the ending
- **1 Dec:** [stake pass](in-progress/stake-pass.md) — kept open for job 4 only: pin seed 158 (window
  0.166) and bake, then play 01_04 and 01_05; the exit label and the job 3 stars are in
- **1 Dec:** [broken bodies look](in-progress/broken-bodies-look.md) — anchors become dark broken rock
  (a LowPolySpace mesh), repulsors a pale rimmed planet with no ring, some plain planets grey; U1–U4
  in and reviewed; next the headset read (U5)
- **1 Dec:** [Part One finale](in-progress/part-one-finale.md) — U1 in and wired: the ending beat, the
  future slot on the post-story layout, the dim ring/nodes and the `END OF PART ONE` card; reviewed
  (sheet keys, pause guard, node material); next the headset read
- **1 Dec:** [freelance voice](in-progress/freelance-voice.md) — U1–U2 code in: the card shows on
  graded `noIntro` jobs, and a slot-rotating pool of six sign-off lines; the six lines and clips
  wait on the sheet mirror
- **1 Dec:** [board opens early](in-progress/freelance-early-board.md) — U1–U2 code in, compile check
  green; the Unity suites still to run: contracts open per chapter (ships, bodies, sold star), the
  board appears with its first contract and the finale keeps the unmapped slot fifth

## Next

- **5 Dec:** timing pass, build, upload

## Later

- **1.1, after launch:** [freelance update](backlog/freelance-update.md) — `90_11`–`90_20`: cards, bakes,
  appended to chapter `90`; the two dark contracts (`90_13`, `90_17`); two or three body contracts
- **1.1, with the update:** [dark systems](backlog/dark-systems.md) — sold-star variant:
  02_05 and 03_02 rebaked dark; the map marker; rebakes, no code
- **1.2, free:** chapter 4, the collapsed body, closes Part One — an idea until 1.1 ships
  ([later chapters](../ideas/later-chapters.md), [release](../design/release.md) §Store framing)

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
  02_07 (seed 86) solves by a bend, time it; 02_09 (seed 183) reads as a bend, not a Clear; their
  suns at the band's edge read beside the system (else prefer the middle band in
  `PuzzleSunPlacementChoice.TryHome` and rebake); shared endpoints stack one ring per route
  (02_01, 02_05, 02_06, 02_09) without clutter; 02_01's Jim names the edge sun; every edge sun level
  with its planets and none an answer; the map cube over each system's centre with no jump on entry;
  the intros' `MaxScaleDelta = 0.5` (tighten to ~0.3 and rescan if they play hard); time the capstone
  (~3–4 min). Optional: count blockers on any ship's run for `Any` fleets and put 02_05/02_06 back to
  `MinBlockers = 1` if the shipped fields pass.
- **Chapter 3 headset pass** (seven plans closed 2026-12-01, [broken bodies](../solutions/bake/broken-bodies.md),
  [lessons](../lessons.md)): chapter 3 opens after 2-9 with its opener and the third map system on the
  arc, every node in seated reach and no jump on entry; anchors read as broken rock through the map's fade
  and are solved through their neighbours; the three repulsor jobs show their bump before the first
  pinch and read as different fields (3-3 shrinks, 3-4 grows, 3-5 shrinks beside the anchor), then
  tune `PushReachFactor` and the repulsor strength; a no-change pinch is refused, every other pinch
  spends; 03_04's narrow window (0.060) plays fair; the capstone's three ships land and the frame
  rate holds; the ending plays once after chapter 3; time each job (~3 min).
- **Script, stake and late tally on the headset** (plans closed 2026-12-01, [lessons](../lessons.md)):
  play 01_01 → 03_06: seat two's three lines land before each closing line, nothing repeats, job 1's
  six receipt lines do not drag (else cut `level_01_01_complete_03`); job 3's manual marks the stars;
  the exit prompt wraps to two lines inside its frame with the leader from its bottom edge; a budget
  fail before a first solve shows `LATE n` on the chapter line, a failed replay does not. Then decide
  [star reactions](../ideas/star-reactions.md). Mirror `map_chapter_tally` and `gesture_prompt_exit`
  to the line sheet if not done; generate `level_02_03_complete_02`.
- **Story arc and job card on the headset** (closed 2026-11-26,
  [note](../solutions/narrative/story-arc.md)): new cards settle under 3 s, versions follow play order,
  the regenerated clips play.
- **Chapter 2 manual entries:** 02_05's repeats 02_01's "bend near the start" (02_05 is the movable
  fan-out: teach finding the shared start), and 02_03's ("Two ships, one budget…") still introduces
  fleets, which 02_01 now does.
- **The sheet mirror:** push every `Levels_en` and `Global_en` change since 2026-11-25 to the line
  spreadsheet before the next sync, or the sync overwrites them: the story-arc lines, the two fuel lines
  and job 1's manual entry, chapter 2's cards and lines, the wire (two lines dropped since 2026-11-25,
  22 keys), the two freelance board bulletin lines, and the four ending keys
  (`run_ending_incoming_01`/`_02`, `run_ending_unmapped_title`, `run_ending_end_card`).
- **Jim's repeats (optional):** cut intro lines that say what the card shows; each cut deletes a
  clip and its downloader key. Keep 2-7's `init_02` (which ship carries what).

## Conventions

- Status line: `**Status:** <now|next|later|archived> · <space shaping|universe|presentation|flow> · updated
  <yyyy-mm-dd> — <summary>`.
- Names: plans that serve one goal share a prefix, `<group>-<part>.md` ([AGENTS](../../AGENTS.md#plans-are-a-morning)).
- Folders: `now` → `in-progress/`; `next`/`later` → `backlog/`; `archived` → `archive/` (parked for
  later, not closed). **Only the user closes a plan.**
  When they say to close it, follow [AGENTS](../../AGENTS.md) (post-mortem in lessons, then delete).
  Run `docs/check.ps1` after moving files.
