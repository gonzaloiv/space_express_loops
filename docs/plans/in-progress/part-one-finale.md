# Part One finale — a hook after the last line

**Status:** now · presentation · updated 2026-12-02 — the release's ending closes on a contract that
will not open and `END OF PART ONE`. U1 in and reviewed; the ending keys are on the sheet, the pause guard
is in, and the dim nodes have their own material. Next the editor run, then the headset read. No bake.

**Related:** [plans board](../README.md) · [release](../../design/release.md) §Store framing ·
[later chapters](../../ideas/later-chapters.md) · [story arc](../../solutions/narrative/story-arc.md)

## Goal

Today the ending lights the map, shows the total, types four console lines and plays Jim's three lines
(`RunEndingView`). It summarises; it does not point anywhere. After Jim's last line, the console
receives one more contract that cannot be opened, a fourth system fades in on the map arc, dim and out
of reach, and a last card reads `END OF PART ONE`. It teaches nothing and explains nothing: it tells
the player more is coming, inside the fiction, and backs the store's "Part One" label.

## Decisions

- **The hook is chapter 4, unnamed.** The incoming contract and the dim system are the broken space
  that 1.2 ships; do not name the collapsed body or give a date. The map title is only `UNMAPPED`.
- **Never explain.** No line says "more chapters coming" in Jim's voice; the console reads like the
  firm's dispatch, as the rest of the console does. Jim's *"The tech team says more are coming."*
  already carries his side.
- **Plays once,** inside the existing ending (the same `run_ending_seen` cookie); a replay of the last
  job does not repeat it.
- **The placeholder is authored and computed:** a dim node cluster and an authored `UNMAPPED` title,
  with the ring and slot from the map layout. Nothing is built at runtime, and it is not a job: no
  selection, no stars, no tally or coverage entry.
- **The console summary is replaced after Jim.** The four on-screen summary lines have done their job
  and the console is not tall enough for six; the beat clears them and types the incoming contract.
- **`END OF PART ONE` is a new authored card** under the ending canvas, hidden until the beat, not a
  console line and not the existing `OUR SPACE` title.
- **Freelance is unchanged:** the board still opens after the ending, so the epilogue appears after the
  hook. The hook's fourth slot is accepted as the freelance slot in 1.0; chapter 4 takes it in 1.2.

## Seams (decided)

- **Future slot is map data, not a fake job.** `PuzzleMap` carries an optional `FutureSystem`
  (centre + radius), absent on normal maps. `RunMap.BuildEnding` appends it after chapter 3;
  `RunMap.Build` stays story-only.
- **The ending map uses the post-ending layout.** `PuzzleMapLayout.Systems` sizes every system by its
  share of the total and re-centres the arc, so the story-only ending map and the map after it
  (story + freelance, `MapRunCookies.BuildMap`) already differ. `RunMap.BuildEnding` lays out
  `Systems(story chapter sizes + [post-story count])`: the three story systems sit exactly where the
  next map puts them, and `FutureSystem` takes the fourth system's centre and radius, where the
  freelance system appears after the ending. No jump; in 1.0 the unmapped system becomes the board.
  `RunEndingState` passes `GetPostStoryLevels().Count`; with no post-story levels there is no
  `FutureSystem` and the beat skips the reveal.
- **The ring joins the real rings.** `SystemRing.For`/`MapSystemOutlines` include the future ring, so
  it is clipped and faded like the others. `RunEndingView` calls `mapOutlines.ShowFuture(true/false)`
  and `MapSystemOutlines` rebuilds when the flag changes; the future ring stays hidden until the beat.
- **The authored parts are scene objects.** A `MapFutureSystemView` under the map root holding the dim
  node cluster and its world-space title, and the `END OF PART ONE` card in the ending canvas; wire
  each with a `SerializeField`, no `PuzzleData` stand-in and no `GetComponent`/`Find` lookup.
- **Cleanup is explicit.** `RunEndingView` hides the placeholder in `Play`, `StopSequence`/`Finish`
  and `Stop`/`OnDisable`; `Finish` runs `StopSequence` before the map returns, so the
  `RunEndingState.Exit → endingView.Stop()` early-return cannot leak it. `PuzzleMapView` is at the
  250-line cap and does not add a second hook.
- **Hide Jim's panel before the beat** (`ttsPresenter.HidePanel()`); the TTS panel is retained after
  the last line and would cover the incoming console.
- **Keys live in both tables.** Add them to `Levels Shared Data.asset` and `Levels_en.asset`; write
  them on the sheet first, then pull, matching the freelance update. On-screen only, no clips. Suggested
  keys: `run_ending_incoming_01`, `run_ending_incoming_02`, `run_ending_unmapped_title`,
  `run_ending_end_card`.
- **Tests.** A fast suite domain test pins the layout seam (`PuzzleMap.Count`, `Chapters`, `TotalStars`
  and `MaxStars` unchanged; the story systems' centres and radii, and `FutureSystem`, equal the
  post-ending map's systems 1–4). "Skipped by `Stop`" is a PlayMode/headset
  check; `RunEndingView` with TTS is not EditMode-testable as it stands.

## Units

### U1 — the beat

- After `jimKeys` finish, before `Finish`: hide Jim's panel, clear the console, type
  `> INCOMING: CONTRACT 04-01` / `> SECTOR NOT MAPPED · HOLD`, reveal the future system and its
  `UNMAPPED` title, then type the `END OF PART ONE` card.
- Pass the beat as the TTS completion callback instead of `Finish`; the beat ends by calling `Finish`.
  Keep the beat coroutine in `sequence` so `Stop` cancels it.
- `RunEndingView` sequences it (it is the ending's orchestrator); `MapFutureSystemView` owns the
  authored nodes/title; `MapSystemOutlines` owns the ring. Keep methods under 25 lines and the type
  under 250 (it is 199 now, so no extra collaborator is needed). `RunEndingView` nulls `sequence`
  before handing over to TTS; the beat stores its own coroutine in `sequence` again so `Stop` cancels
  it.
- The contract id matches the job cards: `JobNumberFor` prints `02-01` (hyphen), so `04-01` is right.
- If U1 runs past a morning, split the scene authoring (nodes, title, card) into its own unit.
- The future slot comes from the `FutureSystem`/`PuzzleMapLayout` seam; the authored nodes sit at
  `FutureSystem.Centre`, scaled to its radius, and use the locked palette. The title has no tally.
- Tests: `FutureSystem` adds no jobs, stars or chapters; the tally and coverage are untouched.
- Exit: fast suite green; the ending plays the beat in the editor; the placeholder is gone when the
  selection map returns.

## Implementation review (2026-12-01)

U1 is in code and wired (layout seam, beat, ring, authored scene objects, four keys); no bug blocks
the editor run or the headset read.

### Follow-ups

- **Mirror the four keys to the sheet.** `run_ending_incoming_01`/`_02`, `run_ending_unmapped_title`
  and `run_ending_end_card` are in `Levels Shared Data.asset` and `Levels_en.asset`, and the board's
  sheet mirror tail lists them; push them to the remote sheet before the next sync.
- **The pause guard.** Fixed: `PlayHookSequence` waits for the pause before `TypeIncoming` and before
  `ShowEndCard` (`95270136`).
- **The dim nodes had reused the planet greys.** Fixed: the three nodes wear `Future Node.mat`, a dim
  slate with a low rim, so they do not read as the grey planets now in a field; U2 item 2 confirms the
  read.

Verified fine: `RunMap.BuildEnding` lays out story sizes + post-story count and `RunEndingState`
passes `GetPostStoryLevels().Count`; `MapChapterTests` pins no added jobs, chapters or stars, and
equal story systems, job positions and future slot against the post-ending map; `PlayHook` hides
Jim's panel and keeps the beat in `sequence`, which ends in `Finish`; `StopSequence` hides the dim
system, the future ring and the end card on every exit; `MapSystemOutlines` rebuilds on the future
flag and resets in `OnDisable`, and draws nothing without a `FutureSystem`; "Future System" sits under
the map root beside the route segments, its fields are wired and its nodes start inactive; the End
Card sits under the ending canvas; `RunEndingView` 200 lines, `MapFutureSystemView` 41, every method
under 25.

### U2 — headset read

1. The beat lands after Jim's last line, not over it.
2. The dim system reads as "not yet", not as a locked job the player should be able to open; its
   `UNMAPPED` title and nodes are legible at seated distance.
3. The future ring does not clip into chapter 3's ring or read as a fifth system.
4. The ending stays non-interactive; pinching during the beat does nothing and makes no error sound.
5. After the ending, the selection map shows the freelance system where the unmapped one was: no
   placeholder remains, no duplicate system, and the story systems do not move or resize. Decide
   whether "unmapped becomes the board" reads well or needs a line in the board bulletin.
6. `END OF PART ONE` is legible and lands after the dim system, not over it.
7. The whole ending stays under about 40 s.
