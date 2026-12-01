# Script pass — fixes and the three structural lines

**Status:** now · presentation · updated 2026-12-01 — before the 5 Dec timing pass: the on-screen
fixes, the spoken fixes and cuts, Jim's want (seat two), one client witness; the star reactions only
if the headset run asks for them. Lines and clips; code only in U5. U1–U4 in (U4 on 03_01) and
their clips generated; the sheet mirror and U5 remain.

**Related:** [plans board](../README.md) · [story arc](../../solutions/narrative/story-arc.md) (keys,
clips, the sheet mirror, and the script's guardrails: show the theme, never say it)

## Goal

The script dramatises the arc instead of stating it: Jim wants something, the theme is never said
out loud, the manual teaches rules instead of answers, and nothing on screen is wrong.

## Rules for every unit

- Lines live in `Levels_en` / `Global_en`; mirror every change to the line sheet before the next sync
  (board §Open tails, the sheet mirror).
- A spoken change keeps its key and regenerates its clip. A new or cut key also updates the
  `Downloader - OS` scene's `TableDownloader.keys`; leave no stale mp3.
- Manual entries: one rule plus one fine print, ~90 characters.

## Units

**Landed 2026-12-01:** U1–U4 in; the changed and new spoken keys are queued in `TableDownloader.keys`
and their stale mp3s removed, so the clips still need generating (none exist for the four new lines).
The line sheet mirror is still pending.

### U1 — on-screen fixes (no clips)

- On-screen fixes (values in §Hand-off): `review_panel_body`, `level_01_06_init_cargo`, the
  01_01 / 01_02 / 02_01 manual entries, typographic quotes in `sector_wire_03`/`_10`/`_18` and
  `level_03_03_complete_02`.
- Change 4: the 03_01 and 03_03 manual entries drop the instruction.
- Exit: strings in, the fast EditMode suite green (`SectorWireTests`, key tests).

### U2 — spoken fixes and cuts

- `level_03_06_init_02` (missing verb), `level_01_02_complete_03` (the repeated fuel line),
  `chapter_02_init_02` (change 2), `level_01_04_complete_02` (hyphen; clip only if it reads
  differently).
- Cut the thesis line (change 3): its mp3 is gone, and its key `level_03_06_complete_03` now holds
  U3's seat-two line, so the numbering has no gap.
- Exit: changed keys listed in the commit, their clips regenerated, the downloader list matches.

### U3 — Jim's want (seat two)

- Three new lines (change 1) on 01_01, 01_07 and 03_06: each before the job's closing line (job 1's
  map prompt, chapter 1's slogan), and 03_06's after the auditor line, so it is the run's last word. Keys stay consecutive, no gaps: a job's lines play
  sorted by key, so a new line takes the slot it plays in and the lines after it move up one.
- Exit: keys, clips and downloader entries in; each plays in place in the editor.

### U4 — the client witness

- One chapter 3 line where a client notices the cargo came back wrong (change 5). Pick the job by
  reading chapter 3's cards in order; do not use 03_05 (it holds the denial) or 03_06.
- **Chosen: 03_01, the Museum of Small Disasters** (the name that notices damage). New
  `level_03_01_complete_03`: *"The museum counted the cracks. There is one more than catalogued."*
- Exit: key, clip and downloader entry in.

### U5 — headset run, then the star reactions (decide)

- Play 01_01 → 03_06 on the headset: the new lines land, nothing repeats, the arc reads as a turn.
- Time job 1's receipt: six lines now. If it drags, cut `level_01_01_complete_03` (*"You bend space.
  Ships get through."*) first.
- Then decide change 6, the star reactions: a 1★ and a 3★ job read the same today. If yes, three
  `Global_en` keys + clips, played after the job's own complete line, **the first time** the player
  earns each band (the `HeardJobLines` pattern), never every job; skip jobs with no stars. The hook
  goes in `PuzzleCompleteState.Speak`. Stars are entropy left, so 3★ is praise:
  - 3★: *"Hardly touched the margin. The ledger is suspicious."*
  - 2★: *"It landed. It cost what it cost."*
  - 1★: *"That cost more than it paid. Do not do the math."*
- Exit: the run done, and change 6 either shipped with a test or dropped here.

## Hand-off — clips to create, sheet rows to update

### Clips to create (already queued in `TableDownloader.keys`)

The stale mp3 for each changed key was removed, so these lines are silent until regenerated (`StreamingAssetsSpeaker` skips a missing file).

| Key | Line |
|---|---|
| `chapter_02_init_02` | Bad news. Nobody has asked how. |
| `level_01_02_complete_03` | The star did the work. The ledger is happy. |
| `level_03_06_init_02` | Three ships, one origin. Every broken body in the sector is between us and them. |
| `level_01_01_complete_05` | That was seat two's first job. Seat two has not had many. |
| `level_01_07_complete_05` | The tech team wants to give us more work. I want to keep the lights on. Same thing, apparently. |
| `level_03_01_complete_03` | The museum counted the cracks. There is one more than catalogued. |
| `level_03_06_complete_03` | Seat two stays open. That is the whole plan. |

Renamed so seat two plays before the closing line (a job's lines play sorted by key): the job 1
prompt is now `level_01_01_complete_06_win` and the chapter 1 slogan `level_01_07_complete_06_laughing`,
their mp3s renamed with them (no regeneration). Rename both rows in the sheet too.

Conditional: `level_01_04_complete_02` (*"…sent a thank-you note…"*) keeps its clip unless the voice
reads the hyphen differently. The cut thesis line's mp3 is removed; its key `level_03_06_complete_03`
now carries the seat-two line, queued above.

### `Levels_en` rows to update in the remote sheet

| Key | New value |
|---|---|
| `level_01_01_init_manual_entry` | Welcome, new employee. One push at launch, then the field steers it. Wrap from any room. |
| `level_01_02_init_manual_entry` | The star is not a planet. It bends all the same. Stellar mass is included in your licence. |
| `level_02_01_init_manual_entry` | Two ships, one origin. Bend near the start. Late is still late, times two. |
| `level_03_01_init_manual_entry` | An anchored body does not answer the Wrap. The audit is not your concern. |
| `level_03_03_init_manual_entry` | A repulsor pushes, not pulls. All pushes are billed. |
| `level_01_06_init_cargo` | a prepaid 2038 funeral urn |
| `level_03_03_complete_02` | A planet that pushes. The audit form has no box for that. I ticked “other”. |
| `level_01_04_complete_02` | Madame Fink sent a thank-you note. It is mostly complaints. |
| `level_01_02_complete_03` | The star did the work. The ledger is happy. |
| `chapter_02_init_02` | Bad news. Nobody has asked how. |
| `level_03_06_init_02` | Three ships, one origin. Every broken body in the sector is between us and them. |
| `level_01_01_complete_05` | That was seat two's first job. Seat two has not had many. |
| `level_01_07_complete_05` | The tech team wants to give us more work. I want to keep the lights on. Same thing, apparently. |
| `level_03_01_complete_03` | The museum counted the cracks. There is one more than catalogued. |
| `level_03_06_complete_03` | Seat two stays open. That is the whole plan. |

`level_03_06_complete_03` is an edit, not a delete: its old text (*"The bodies are still broken. The
deliveries still land."*) becomes the seat-two line. Rows to **add** (not yet in the sheet):
`level_01_01_complete_05`, `level_01_07_complete_05`, `level_03_01_complete_03`. Rows to **rename**,
text unchanged: `level_01_01_complete_05_win` → `_06_win`, `level_01_07_complete_05_laughing` →
`_06_laughing` (rename before adding the new `_05` rows).

### `Global_en` rows to update in the remote sheet

| Key | New value |
|---|---|
| `review_panel_body` | I’m Gonzalo, the solo dev behind Our Space. Your reviews keep this project alive! Got 10 seconds to leave a rating? |
| `sector_wire_03` | > WIRE: WRAP MAKER: ‘SAFE WITHIN LIMITS’ |
| `sector_wire_10` | > WIRE: TIME WRAP PROTOTYPE “ON SCHEDULE” |
| `sector_wire_18` | > WIRE: ‘ROUTINE,’ SAYS OUR SPACE CORP |
