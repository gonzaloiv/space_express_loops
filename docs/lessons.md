# Lessons

Rules learned while building the game, grouped by where they apply. Closed plans are logged in
[CLOSED.md](plans/CLOSED.md); this file keeps only what should change how we work next time. It was a
post-mortem log until 2027-01-02; the full text is in git.

## Planning

- Before planning a lesson, ask what the player does differently. If the answer is "nothing, but the
  validator checks more", it is a harder version of an old job.
- Two jobs need two different contracts. A difference only playing can show is one job twice.
- Test a feel or layout change on the headset before building the next plan on top of it. For a layout,
  fixed transforms and no code first: the 2026-11-10 panel bank was built, then rolled back the same day.
- Test a new idea outside the run, in its own assets, so a "no" costs nothing. When the answer is yes,
  plan its content (ids, lines, clips) at once; the code is the small part.
- Plan a dated fallback for a risky mechanic up front.
- At most one plan for a chapter's jobs and one per new mechanic, with one shared headset checklist.
- Check a review's claims against the shipped text and code before acting on them.

## Jobs and bakes

- Measure before adding a second way to bake: the search was never the bottleneck
  ([one bake path](solutions/bake/one-bake-path.md)).
- Size a scan from CPU per seed ÷ workers, not from a 20-seed run
  ([timings](solutions/bake/seed-scan-timings.md)).
- A teaching job can fail on tolerance alone. Aim for an answer window of at least 0.15 where the lesson
  is placement ([stakes](solutions/flow/chapter-one-stakes.md)).
- After any physics or bake change, replay the stored answers of every shipped job. 02_07 and 02_09 both
  stopped being solvable with nothing to say so.
- A stored answer must meet the contract, and sit on the frame of a fixed job. Review a data migration
  before running it.
- A rule the generator does not plan for is a generator change, not a seed scan.
- Settle the picture (where the star sits) on the headset before scanning seeds against it.
- A bound taken from the answer it should screen is a record, not a check.
- An unset `Relation` silently bakes `Separate`.
- Fix ids to play order before the first bake. Renumbering later touches assets, contracts, lines and
  clips at once.
- A strange bake result can be a pipeline bug: compare it with the scan.

## Story, lines and clips

- Edit the sheet, pull, delete the old clip, download, in that order; then check that every spoken key
  has exactly one clip. Editing a line in place keeps the old mp3.
- Read lines in the order the player meets them, across the card, bulletin, wire and Jim. Repeats and
  spoilers only show up in sequence.
- Derive anything read in order (versions, wire lines, job numbers) from play order or solved count,
  never from the id.
- When a job joins or leaves a chapter, check the wire's story beats, not only its key count.
- A line that outlives an update names the thing, not its number ("TEN JOBS" goes stale).
- Key a one-off announcement on the condition it announces, not on the flow step that causes it today.
- A caption that overflows its panel is a layout bug; fix the panel, not the line.

## Hands, prompts and feedback

- A hand that loses tracking looks like a hand letting go. Only fingers seen open are a release.
- Close a prompt on the player's action, never on a timer.
- Following and releasing are separate knobs: fast when far, steady up close.
- A field cue shows what the player changed, not everything that is there.
- A role marker decorates the thing; it never replaces it. Swapping a planet for a ring lost the size cue.
- A total drawn on one item's frame reads as that item.
- Draw marks from the domain values (`PuzzleGrade`), never from a count or a copied limit.
- When the picture of a system changes, Jim has to say it; fine print gets missed.

## Layout and art

- Anything laid out relative to the field converts through its owner's transform, and its test runs under
  a moved and yawed parent.
- Size what is laid out per item by the item, not by a share of a fixed total, and test the largest count
  that will ship.
- Check a layout from the eye position before writing its rules.
- A pooled body keeps its last material's colour: repaint after every swap. Check new materials against
  the pulse and the map fade (`LitRim`).
- Edit prefabs in place so file ids survive, and let Unity assign GUIDs. Recurring stray `.meta` changes
  are a symptom: seven clip pairs once shared a GUID.

## Flow, data and platform

- When a state takes over another's duties, move them in one change with the scene wiring.
- Before changing a data path, list its readers and its writers separately.
- Copying a sibling sum copies its filter; check what the new count is about.
- A step that a system event can restart keeps its caller's callback outside the coroutine.
- Before adding a pause, list every `Time.unscaled*` reader and decide for each. A system with its own
  timeline (TTS) handles its own pause.
- A check compiled out of the editor needs its wiring read in the scene; Play mode cannot catch it.
- Ticks never cut a sound (`PlayOver`), transitions do (`Play`), and one owner plays each beat.
- A `_Modules` type exposes verbs; the game's tuning lives in assets the game owns.
- Read the scene diff before a commit: debug overrides in `Game.unity` have shipped twice.

## Tests and measuring

- Tests read the domain constant, not a copy of its value. A test comparing two constructors proves
  nothing once one calls the other.
- Judge Quest frame rate from `adb logcat -s VrApi`, and use the profiler only to find what costs time.
- Never pass `-quit` with `-runTests`; it reports zero tests.
- Background editor work releases its assets on `beforeAssemblyReload`; its completion callback never
  runs on a reload.
- Format machine-read reports with `InvariantCulture`.
