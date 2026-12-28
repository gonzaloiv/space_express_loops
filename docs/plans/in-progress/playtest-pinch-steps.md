# Playtest — the pinch prompt in three steps

**Status:** now · presentation · updated 2026-12-28 — the first prompt follows the pinch: pinch, keep
holding until the path is right, let go. Built; the sheet rows and the headset pass remain.

**Related:** [plans board](../README.md) · [prompts that wait](../in-progress/playtest-prompts.md) ·
[the pinch](../in-progress/playtest-pinch.md)

## Goal

"Pinch to scale" never says to hold, or that letting go launches the ship. A first-time player should
learn all three from one prompt, in job 1.

## Decisions

One prompt beside the cube changes its words. It never closes between steps.

| Step | Shows while | English |
|---|---|---|
| Pinch | not pinching | `> PINCH TO SCALE` (today's) |
| Hold | pinching, the path misses | `> KEEP PINCHING: GUIDE THE LINE TO THE PLANET` |
| Let go | pinching, the path arrives | `> LET GO TO LAUNCH` |

- **It follows the player both ways.** Losing the path returns to Hold. A step changes only after its
  condition has held for 0.15 s, so the words do not flicker at the edge of the window.
- **Letting go too early** returns to Pinch. Letting go on a path that arrives closes the prompt.
- **Learned on a solve**, not on the first pinch, so leaving or restarting job 1 brings it back. This
  replaces the Scale row in [prompts that wait](../in-progress/playtest-prompts.md).
- **Build after [the pinch](../in-progress/playtest-pinch.md) U2.** The let-go step reads the release,
  so it must use that plan's release delay, or the words flicker on a blink.
- **Art:** Pinch and Hold use today's loop. Let go is caption only, since a pinching hand would
  contradict it. A loop of a hand opening can come later.

## Units

### U1 — the steps

- Add `Learning/PinchSteps.cs` in `Assets/_Game/Features/GesturePrompts/`: a plain class that takes
  whether the path arrives while pinching (`null` when no pinch is shaped) and the time, and returns
  the step.
- `SpaceShapingController` exposes the live path as one read-only property: no value when no pinch is
  being shaped, otherwise `run.LastResults.AllArrived()`. The preview already refreshes `LastResults`
  every 0.075 s. Do not read `Readout` during a pinch: it carries no path result then. The file is at
  246 lines and the type must stay under 250 (AGENTS.md), so the property is at most three physical
  lines. Return no value when `run` is null (after `Exit`) as well as when no pinch is being shaped.
- When no pinch is shaped the input is `null`, and `shapingView.Readout.PredictedSolved` decides: the
  launched path arrives, so the prompt closes; or it misses, so it returns to Pinch. The step on screen
  cannot decide it, since it trails the path and a quick release would end on the wrong words.
- Exit: EditMode tests cover pinch → hold → let go, losing the path, the 0.15 s delay, and an early
  and a good release.

### U2 — the panel

- `GesturePromptPanel` and `GesturePromptPool` get a way to swap the content of a prompt that is
  already up, without the boot animation. `ShowArt` already fits the frame to the caption.
- `GesturePromptPresenter` holds the two new contents and the controller as serialized references
  (wire them in `Game.unity`), and applies the step each frame while Scale is up.
- `GameGesturePromptSource` stops completing Scale on `PinchCommitted` and gets a report method like
  `ReportStars`. `PuzzleEditionState.OnSolved` calls it outside the `!puzzle.noGrade` guard that
  `ReportStars` sits under, or no-grade jobs never learn Scale.
- Scale still has to close on a let-go that arrives. Today its close comes from the `Completed(Scale)`
  that `PinchCommitted` raises; once that stops, the presenter closes Scale itself on the let-go, as it
  already closes Stars, Exit and Spend. Otherwise Scale stays up until the solve, which is after the
  ships land, and `PinchLesson.HoldsSpend` holds Spend back until then, which on a failing first job
  never comes.
- Exit: Scale is saved as learned only on a solve; the GesturePrompts and fast suites are green.

### U3 — the words

- Add `gesture_prompt_scale_hold` and `gesture_prompt_scale_release` to the **sheet** first, then to the
  `Global` tables. A pull deletes local keys that the sheet does not have.
- Create the two content assets in `Assets/_Game/Resources/GesturePrompts/`, both of kind `Scale`.
- Exit: both captions fit the frame in English (Spanish was removed from the game 2026-12-28). To
  confirm: caption fit has not been read on screen yet.
- To confirm in the editor: the new serialized controller reference on the presenter is wired in
  `Game.unity`, and the sheet is reachable for the two keys.

## Manual check (headset)

1. Fresh save, job 1: the prompt says to pinch and waits.
2. Pinch and hold: it asks to keep pinching, without closing or jumping.
3. Reach the planet with the line: it says to let go. Go past it: it returns to keep pinching.
4. Move slowly around the edge: the words do not flicker.
5. Let go too early: it asks to pinch again.
6. Let go on a good path: it closes, and the ship arrives.
7. Leave job 1 before solving it and return: the prompt is back. After a solve it never returns.
8. The goal line and the prompt can be read together.
