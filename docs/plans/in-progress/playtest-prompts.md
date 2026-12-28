# Playtest — prompts that wait

**Status:** now · presentation · updated 2026-12-28 — gesture prompts are larger and close when the
player acts, never on a timer. Built; the headset pass remains.

**Related:** [plans board](../README.md) · [the pinch](playtest-pinch.md)

## Goal

In a headset people look around first. A prompt that leaves after 6 s is gone before it is read.

## Decisions — what closes each prompt

| Prompt | Closes on | Learned on (unchanged) |
|---|---|---|
| Enter | entering a job | the same |
| Scale | letting go on a path that arrives ([three steps](playtest-pinch-steps.md)) | a solve |
| Move | the first completed move | the same |
| Goal | the end of the run | never; job 1 always shows it |
| Stars | the first committed pinch | a solve |
| Spend | the next committed pinch after it appears | the end of a run that can fail |
| Exit | the first committed pinch | leaving through the menu |

Stars, Spend and Exit teach something the player does not do on the spot, so they close on the next
edit. **Closing is not learning:** an unlearned prompt comes back in the next job, as today.

## Units

### U1 — no timer

- Delete `showSecs` from `GesturePromptContent`, its assets and the panel.
- `PinchCommitted` fired only on a job's first pinch; it now fires on every one, so Spend can close on
  the next.
- Today `Completed` both closes and learns. Give the presenter its own close for Stars, Spend and Exit.
- Spend waits for Scale **and** Stars to leave, so it takes the empty place by the post. The pinch that
  opens Spend must not also close it.
- Exit: tests cover the table, including Spend's order; the fast suite is green.

### U2 — larger

- Scale the prompt prototype in `Game.unity`; start at 1.5×. Grow the offsets with it so no prompt
  covers the cube, the ship's line or the post.
- Check the fullest case: a movable job where Move, Exit and Stars are all unlearned. If they crowd,
  Exit waits for the others.
- Exit: every caption fits its frame, in every shipped language.

## Manual check (headset)

1. On a fresh save, look around the room for 30 s: the Enter prompt is still there.
2. Enter job 1: Scale and Goal both stay, readable from the seat.
3. Pinch and let go on a path that arrives: Scale closes; let go too early and it asks to pinch again.
4. Job 2: Exit stays until the first edit.
5. First starred job: Stars closes on the first edit, then Spend appears; Spend closes on the next.
6. First movable job: the prompts do not overlap or hide the cube.
7. Leave a job with prompts open: none remain on the map.
