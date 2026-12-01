# Jim's transmission — a voice that wavers

**Status:** idea · audio · updated 2026-12-01 — make Jim sound transmitted, not just filtered: the
band is set, the movement is not.

**Related:** [lore](../design/world/lore.md) §The console · [story arc](../solutions/narrative/story-arc.md)

## Today

Jim's clips play through the `Speaker` object in `Game.unity` (`StreamingAssetsSpeaker`, the `TTS`
mixer group) with a fixed radio band, set 2026-12-01: high-pass **450 Hz** (Q 1.2), low-pass
**2600 Hz** (Q 1.8, a slight nasal peak), distortion **0.8**. If he gets hard to follow on the Quest
speakers, raise the low-pass back toward 2900 Hz first.

## The idea

One small component on the speaker, every amount an inspector value tuned on the headset:

- **Drift.** Wander the low-pass cutoff about ±10% over a few seconds (smooth noise), like a weak
  carrier. The cheapest part and most of the effect.
- **Dropouts.** Now and then, a 40–80 ms dip in volume and cutoff while a line plays, so the
  transmission wavers. Rare enough that no word is lost.
- **Squelch.** A short click and static burst as each line starts and ends, from an authored
  `SynthPatch` through the existing `SynthCuePlayer`; it needs the presenter's line start/end.

Rules: the filters stay authored on the speaker (serialized references, nothing added at runtime);
the component only moves their values. It must not touch the clip timing the card and flow wait on.

## Why not now

The narrower band is new and unheard on the headset; judge it first. The drift alone is a small change;
the squelch is most of the cost (about a morning with the timing).
