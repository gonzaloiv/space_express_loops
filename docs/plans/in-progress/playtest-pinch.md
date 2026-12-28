# Playtest — the pinch

**Status:** now · space shaping · updated 2026-12-28 — an edit is charged only when the player lets go,
and the cube follows the hands without a lag. Built, then
corrected twice after headset tries (see U4 and U5); the headset pass remains.

**Related:** [plans board](../README.md) · [the cube](../../design/systems/cube.md) §Tuning ·
[core loop](../../design/core-loop.md) §3 · then: [entropy](playtest-entropy.md)

## Goal

A first-time headset player lost entropy with both hands still pinched, and felt a delay between hands
and cube. Holding never spends; letting go commits the value the player saw.

## What happens today

- **Early commit (from the code, not reproduced yet).** When the point between the pinches leaves the
  cube, `CubeGestureSession.TryScaleUniverse` ends the scale; the controller reads that as a release and
  commits. It was built so hands dropped to the lap do not drag the scale along: keep that part.
- **Lag.** The scale eases with `scaleSmoothSecs` 0.2, about 0.6 s to catch up, and a release commits
  the trailing value.
- **Release.** One frame with fewer than two hands pinching commits — both lifting, or one hand
  letting go — so a tracking blink counts as letting go
  (`CubeGrabListener.Update` ends the grab at count 0; at count 1 `SetScaling` drops).

## Decisions

- **Following and releasing are separate knobs.** The lag steadied the value; removing it alone would
  make an accidental release worse.
- **Follow by gap:** far from the hands' value the cube catches up fast (start at 0.05 s); close to it,
  it stays steady (0.2 s; 0.15 let the tremble through).
- **Release needs a moment:** fewer than two hands pinching must stay open about 0.1 s. Pinching
  again inside that time carries on the same edit. A one-hand move still ends at once.

## Units

### U1 — holding never commits

- Pinch centre outside the cube: freeze the scale and keep the gesture alive. Back inside: carry on
  from the frozen value, with no jump (rebase the start scale and hand distance on re-entry). Commit
  only on release.
- A lock, hide or exit during a hold ends the gesture and drops the edit without charging it.
- `CubeGestureSession` is near the 250-line limit (234 lines; 254 with its settings struct): move the
  two-hand scale to its own type (`CubeScaleGesture.cs`) first, with the hold, release and end
  lifecycle and per-tick elapsed seconds as an input. Make it public like `CubeGesture` so the test
  assembly can drive it (no `InternalsVisibleTo`).
- Exit: tests in `Assets/_Game/Features/Puzzles/Tests/Views/EditMode/` cover drift out, drift back,
  release while outside, and lock (end) while held.

### U2 — follow and release

- Follow by gap, plus the release delay (`CubeGrabListener.cs` keeps the gesture alive while the
  count is below two). During the delay the scale holds the value from just before the fingers
  opened, so opening the hand does not change the edit. The zone stays scaling until the delay
  expires, then commits once. A one-hand move still ends at once.
- All three times are serialized on the `CubeGrabListener` in `Cube.prefab`; `scaleSmoothSecs` goes.
- The map's cube is the `Map Cube` instance of `Cube.prefab` (`Game.unity`): it reads `IsScaling` and
  locks at `enterAt` through `MapCube.Lock`, which ends the hold at once; check that entering a job
  still feels right.
- Exit: tests cover the follow curve, a blink shorter than the delay and a real release; the Views
  EditMode suite (`DigitalLove.Game.SpaceShaping.Views.Tests.EditMode`) and the fast suite are green.

### U3 — docs

- Update [the cube](../../design/systems/cube.md) §Tuning with the three knobs and the hold rule.

### U4 — the grab felt worse

- The scale froze as soon as the point between the pinches left the cube (about 8 cm on job 1), which
  happens in a normal stretch with one hand. A scale under way now follows up to `scaleReachFraction`.
- The faster follow shook more and moved further while the fingers opened. The cube now follows at the old
  0.2 s within a gap of 0.05, and speeds up only beyond it.
- Exit: the Views suite is green; the headset says the grab is better than before the plan.

### U5 — the edit let go by itself

- A hand that lost tracking dropped the grab, and the SDK takes it back only on a new pinch on the cube, so
  a pinch that never opened still committed after 0.1 s. The scale now reads the hands themselves
  (`CubeHeldHands`): a lost hand pauses it with no time limit, and only fingers seen open are a release.
- `ReleaseSecs` 0.1 → 0.15.
- Exit: tests cover a lost hand, its return pinched and its return open; on the headset no edit commits
  while both hands stay pinched.

## Manual check (headset)

1. Before U1, pinch, drift both hands off the cube and keep pinching: confirm the early commit.
2. After U1, do the same: nothing launches and nothing is charged.
3. Stretch with one hand while the other stays still: the cube follows all the way, without stopping.
4. Bring the hands back: the scale carries on without a jump.
5. Drop both hands to the lap still pinched, then let go: the frozen value commits once.
6. Pinch fast and let go at once: the result matches what the hands showed.
7. Hold still on 01_05, the narrowest job: the value does not tremble.
8. Hold for 20 s: no release happens by itself.
9. Let go ten times: each one commits promptly. If it feels sticky, shorten the delay first.
10. Leave the job from the menu while holding a pinch: nothing is charged and nothing launches.
11. While scaling, turn away so one hand leaves the headset's view, still pinched, then look back: nothing
    launches and the scale carries on. Do it again and open that hand out of view: it commits when the
    hand is seen again.
12. On the map, pinch the selection cube to grow the diorama and let go early: it snaps back after a
    beat; re-pinch inside that beat and it carries on. Pinch to enter: the job opens as before.
