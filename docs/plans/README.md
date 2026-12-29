# Plans — the board

What is being built: **Now → Next → Later**. Each plan's `**Status:**` line matches its row here.
Store release: €4, 6 Dec, 21 story jobs + 10 freelance at launch (10 more in the first update); scope
and schedule in [release](../design/release.md). Post-mortems in [lessons](../lessons.md).

## Now

Nothing in progress; the headset checks are in [open tails](#open-tails).

## Next

- **5 Dec:** timing pass, build, upload
- **1.1, free:** [freelance update](backlog/freelance-update.md) — paused; `90_11`–`90_20` are baked and
  wait on their ten card texts, then list and playtest

## Later

- **1.2, free:** chapter 4, the collapsed body, closes Part One — an idea until 1.1 ships
  ([later chapters](../ideas/later-chapters.md), [release](../design/release.md) §Store framing)

- Ideas (not plans): [docs/ideas](../ideas/README.md).

## Archive

Plans parked for after the release, kept so they are not lost (`archive/`).

- [Boot on one line](archive/boot-one-line.md) — the console boot on one text, not one object per line.

## Open tails

One line each: what is left and where it lands.

- **Freelance board on the headset** (plans closed 2026-12-04, [note](../solutions/flow/freelance-board.md)):
  fresh save, the board appears after 01_07 with `90_01`–`90_05` open and the pulse stays on 02_01;
  chapter 2 opens `90_06`–`90_10` with no second bulletin; a contract solve stamps stars but not
  coverage or the wire; the ending plays once at 03_06 with the story's star total, the unmapped slot
  fades in fifth with no jump, and the five systems stay in seated reach; ten open contracts breathing
  read as open, not as ten focus markers (else hide locked contracts until they open); `90_05` plays
  fair; time five contracts (~1.5 min each); decide whether the ending's pulse on the board reads as
  a hint. Not yet run: the bake-heavy Creator suite in the bake checkout.
- **Contract voice on the headset** (plan closed 2026-12-04, [note](../solutions/flow/freelance-board.md)):
  the contract card stays readable in play without hiding the field, cube or stars; a delivery plays
  one Jim line and the map returns with no wait; `90_01` and `90_02` play different lines, a failure
  stays silent; job 1 still has no card; decide whether six lines hold over twenty contracts.
- **Stake pass on the headset** (plan closed 2026-12-02, [note](../solutions/flow/chapter-one-stakes.md)):
  a first-time player solves 01_04 (seed 158, window 0.166) by choosing where, not by precision; play
  01_05 (window 0.015) and rescan it for ≥ 0.15 if it reads as precision; a player stuck on a bad edit
  connects "re-enter to reset" with a restart (a reset button only if not); job 3's stars read as new
  before the first pinch.
- **Dark systems on the headset** (plan closed 2026-12-02, [note](../solutions/bake/dark-systems.md)):
  02_05 and 03_02 read as a sold star, not a missing asset; both stay fair with one more planet (time
  them); 02_05's card line fits; the lit neighbours (02_03, 02_06, 03_01, 03_03) are unchanged; a dark
  map node reads as deliberate, else add the sold-star marker (a "no sun at all" test, ~half a day).
- **Part One ending on the headset** (plan closed 2026-12-02, [note](../solutions/narrative/story-arc.md)):
  the beat lands after Jim's last line; the dim `UNMAPPED` system (planet models) reads as "not yet",
  its ring does not clip chapter 3's; pinching during the beat does nothing; afterwards the board
  takes the slot with no leftover or jump; `END OF PART ONE` lands after the system; the ending stays
  under ~40 s; decide whether "unmapped becomes the board" needs a bulletin line.

- **Field wells** (on in `Puzzle.prefab`): describe them in [the cube](../design/systems/cube.md)
  §Feedback; decide whether `LatticeWells` keeps its toggle; `LatticeMeshBuilder.SamplesPerLine` back
  from 48 to 32.
- **Endpoint markers** (origin and destination now carry a spinning diamond, 2026-12-02): delete the
  unused `OpenRing.asset` (nothing references it); `FilledRing.asset` still serves the interchange.
- **Entitlement on a store build** (plan closed 2026-11-30, [note](../../Assets/_Modules/Docs~/solutions/best-practices/meta-entitlement-gate.md)):
  owning account boots as before; airplane mode still starts; a sideloaded build on a non-owning
  account closes within 10 s; one entitlement line in logcat. Push `_Modules` before the parent.
- **Broken bodies look on the headset** (plan closed 2026-12-01,
  [note](../solutions/bake/broken-bodies.md), [lessons](../lessons.md)): a first-time player names the
  anchor and the repulsor without being told, with grey planets in the field; the rock reads as a
  broken planet; both bodies read through the map's grey fade; grey reads as an ordinary planet (tune
  the one-in-three share); a pooled anchor, repulsor or grey body looks right in the next job; the
  frame rate holds on 03_06.
- **Story lines on the headset** (plan closed 2026-12-29, [note](CLOSED.md)): solving 1-1 goes from Jim straight to the
  map; 1-2's bulletin plays once; in 1-3, 1-6, 2-1, 2-5, 2-6, 3-1, 3-2 and 3-3 Jim's first line makes sense after the
  card; every subtitle matches its clip; two receipts in a row do not feel rushed; 2-1 is understood without the star
  line; the wire's museum line fits after 3-2.
- **Job 1 on the headset** (plan closed 2026-12-29, [note](CLOSED.md)): the cube is in front of the sun and both hands
  reach it; the opening flight crashes into a planet you can see; the goal line matches its planet's colour; the ship's
  line, cube and prompts do not cover each other.
- **The pinch on the headset** (plan closed 2026-12-29, [note](CLOSED.md)): a hand lost while pinched launches nothing;
  a 20 s hold never releases; ten releases each commit promptly; 01_05 does not tremble; leaving a job mid-pinch charges
  nothing; entering a job from the map still feels right.
- **Prompts on the headset** (two plans closed 2026-12-29, [note](CLOSED.md)): on a fresh save the Enter prompt waits
  30 s; job 1 goes pinch, keep pinching, let go, without flicker at the edge; an early release asks to pinch again; Stars
  then Spend; no overlap in the first movable job; none remain on the map; both new captions fit their frame.
- **Entropy on the headset** (plan closed 2026-12-29, [note](CLOSED.md)): bar and room drain together and recover when
  the hands return; the bar behind the planets is in the seated view and not hidden by
  prompts; its red line past the left end is obvious; a miss past zero restarts,
  an arrival past zero solves; job 1 shows no strain; the map and a retry start neutral; the darkest room is comfortable.
- **Chapter 2 headset pass** (plans closed 2026-11-27 and 2026-11-30, [lessons](../lessons.md)):
  02_07 (seed 86) solves by a bend, time it; 02_09 (seed 183) reads as a bend, not a Clear; their
  suns at the band's edge read beside the system (else prefer the middle band in
  `PuzzleSunPlacementChoice.TryHome` and rebake); shared endpoints stack one ring per route
  (02_01, 02_05, 02_06, 02_09) without clutter; every edge sun level with its planets and none an
  answer; the map cube over each system's centre with no jump on entry;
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
  play 01_01 → 03_06: Jim's last line ("You still have a job") lands, nothing repeats;
  job 3's manual marks the stars;
  the exit prompt wraps to two lines inside its frame with the leader from its bottom edge; a budget
  fail before a first solve shows `LATE n` on the chapter line, a failed replay does not. Then decide
  [star reactions](../ideas/star-reactions.md).
- **Story arc and job card on the headset** (closed 2026-11-26,
  [note](../solutions/narrative/story-arc.md)): new cards settle under 3 s, versions follow play order,
  the regenerated clips play.
- **Chapter 2 manual entries:** 02_03's ("Two ships, one budget…") still introduces fleets, which
  02_01 now does. (02_05's was rewritten by [dark systems](../solutions/bake/dark-systems.md).)

## Conventions

- Status line: `**Status:** <now|next|later|archived> · <space shaping|universe|presentation|flow> · updated
  <yyyy-mm-dd> — <summary>`.
- Names: plans that serve one goal share a prefix, `<group>-<part>.md` ([AGENTS](../../AGENTS.md#plans-are-a-morning)).
- Folders: `now` → `in-progress/`; `next`/`later` → `backlog/`; `archived` → `archive/` (parked for
  later, not closed). **Only the user closes a plan.**
  When they say to close it, follow [AGENTS](../../AGENTS.md) (post-mortem in lessons, then delete).
  Run `docs/check.ps1` after moving files.
