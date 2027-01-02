# Closed plans

One comment per closed plan, newest first. The rules we learned are in [lessons](../lessons.md); headset checks nobody has
done yet are in the board's [open tails](README.md#open-tails).

- **2027-01-02 - Boot on one line** - Dropped, not built. The boot still has one text object per line with English text
  in the scene; the broken cursor that prompted the plan was fixed on 2026-11-20. Translating the boot would need it
  again.
- **2026-12-29 - Story lines: a quicker script** - Built: fewer and shorter lines from Jim, a 0.5 s pause, three short
  facts per bulletin, and chapter 1's bulletin after 1-2 instead of 1-1. Not confirmed on the headset. Keep these:
  - Jim's intro never repeats the client or cargo the job card just showed, and a receipt ends on the joke.
  - Chapter 3's bulletin plays after 3-1, so it must not mention planets that push before 3-3 does.
  - Edit the sheet first, then pull: a pull undoes a change made only in the Unity table.
- **2026-12-29 - Playtest: the pinch** - Built and tested; the user says edits feel good. Holding never spends: only
  fingers seen open are a release, and a hand that loses tracking pauses the edit with no time limit. Keep that when
  touching `CubeHeldHands` or `CubeScaleGesture`. The lost-hand and 01_05 checks were not reported done.
- **2026-12-29 - Playtest: the pinch prompt in three steps** - Built and tested, not confirmed on the headset. The
  launched path (`PredictedSolved`), not the step on screen, decides how the prompt ends; the step trails the path. The
  Let go step has no hand loop, only a caption.
- **2026-12-29 - Playtest: prompts that wait** - Built and tested, not confirmed on the headset. Prompts close on the
  player's action, never on a timer, and closing is not learning: an unlearned prompt returns in the next job.
- **2026-12-29 - Playtest: entropy you cannot miss** - Built and tested, not confirmed on the headset. Letting go below
  zero is the last launch; a new pinch once the budget is spent stays refused. `NoFail` jobs (job 1) show no strain or
  danger. The room's tint is the passthrough layer's `colorScale`, restored on disable.
- **2026-12-29 - Playtest: job 1's cube in front** - Rebaked at seed 141 with `HalfTurn` on the contract, not confirmed
  on the headset. The turn is applied after the search, so a rebake keeps it. If the job reads badly, scan a new seed
  with a "cube in front" rule.
