# Script pass — reasoning and exact lines

**Status:** now · presentation · updated 2026-12-01 — the [script pass](../plans/in-progress/script-pass.md) plan's reasoning
and exact line fixes; a companion, not a separate plan.

**Related:** [lore](../design/world/lore.md) · [jobs](../design/jobs.md) ·
[story arc](../solutions/narrative/story-arc.md) · [core loop](../design/core-loop.md)

## The read

The premise and Jim's voice are strong. The script's weakness is structural: it is all **aftermath**.
Jim reports outcomes, nobody in the fiction wants anything on screen, and the mechanic (entropy → stars)
never reaches the writing. The arc is stated in the docs and only half-dramatised in the lines.

Three changes carry the script: **give Jim a want**, **stop explaining the theme in dialogue**, and
**let the score reach his voice**. The rest is polish. The 6 Dec date is a personal goal, not a red
line, so the pass lands before the release: the launch is when most players hear the script.

## Changes, ranked

### 1. Give Jim a want, shown once per act

The docs claim pride → doubt; the lines mostly stay flat deadpan, so the change is asserted, not felt.
Give him one small thing he wants that the player can watch: **seat two**. The boot card already says
`OUR SPACE CORP · DISPATCH CONSOLE · REMOTE SEAT 2` (`Game.unity`), so it costs no art. Canon: you
are the firm's second person and Jim is seat one ([lore](../design/world/lore.md) §You are the new
hire), so the joke is that the seat is fragile, not that it is alone.

- Job 1 receipt (establish, dry): *"That was seat two's first job. Seat two has not had many."*
- Chapter 1 close: *"The tech team wants to give us more work. I want to keep the lights on. Same thing,
  apparently."*
- Chapter 3 close (the want, finally said): *"Seat two stays open. That is the whole plan."*

All three are **lines only**: new `_complete_NN` keys on 01_01, 01_07 and 03_06, plus their clips.

### 2. Chapter 2's opener explains the theme

The opener is a two-line joke: `chapter_02_init_01` *"Good news. Clients love our green initiative."*
then `chapter_02_init_02` *"Bad news. Our green initiative is just me selling two delivery slots under
the same safe limit."* The first line is fine; the second states the theme, and the lore says an
episode never explains itself. The manual (*"The limit is per job, not per ship"*) and the wire
(*"SELLS MULTI-SHIP RUNS AS GREEN"*) already carry the loophole. Rewrite only the second line as a
scene he is pleased with:

> Bad news. Nobody has asked how.

### 3. The ending says the thesis out loud

03_06 ends on `complete_02` *"The auditor says the numbers add up. That is what worries me."* — a good
button — then `complete_03` *"The bodies are still broken. The deliveries still land."*, which says the
theme. **Cut `complete_03`.** Optional: echo the denial in a 03_06 line, *"We never went over the
limit. I said that already."* The roadmap slogan is spoken once already (01_07, chapter 1's close);
leave it.

### 4. The manual states the answer, not just the rule

Two chapter 3 entries hand the player the solution before they meet the body. Keep the world rule and
the fine print; drop the instruction (story arc: one rule plus one fine print, ~90 characters).

- 03_01: *"An anchored body does not answer the Wrap. The audit is not your concern."*
- 03_03: *"A repulsor pushes, not pulls. All pushes are billed."*

### 5. Make one client a witness

The absurd names are relief; absurd names that *notice* are drama. The Museum of Small Disasters is the
model. Add one refusal or one question in chapter 3 — a client who sees the cargo came back wrong. One
line does more than ten wire headlines.

### 6. Let the stars reach Jim (last, optional)

A 1★ and a 3★ job read identically, and the eco rating is the mechanic. A shared three-line pool keyed
on the band, played after the job's own complete line, is the cheap version — but three lines over 19
graded jobs wear out fast. Play each band's line **the first time** the player earns it (the
`HeardJobLines` pattern the fail line already uses), not every job. Lines lean on the fiction (stars =
entropy left), so 3★ is praise:

- 3★: *"Hardly touched the margin. The ledger is suspicious."*
- 2★: *"It landed. It cost what it cost."*
- 1★: *"That cost more than it paid. Do not do the math."*

Cost: a hook in `PuzzleCompleteState.Speak` (`Assets/_Game/Flow/PuzzleCompleteState.cs:93`), three
`Global_en` keys and clips. Skip jobs 1–2 (no stars). Decide after the headset run of 1–5.

## Line fixes

On-screen strings (client, cargo, manual, wire, review panel) need no clips. A **spoken** change keeps
its key and needs its clip regenerated; a cut or new key also touches the `Downloader - OS` list
([story arc](../solutions/narrative/story-arc.md) §Only spoken keys need clips).

### On-screen

| Key | Current | Fix |
|---|---|---|
| `review_panel_body` (Global) | *"…the solo dev behind Space Express Loops…"* | *"…the solo dev behind Our Space…"* — names another game. |
| `level_01_06_init_cargo` | *"a pre-paid 2038 funeral urn"* | *"a prepaid 2038 funeral urn"* (the spoken line says *prepaid*). |
| `level_01_01_init_manual_entry` | *"…then the field steers."* | *"…then the field steers it."* |
| `level_01_02_init_manual_entry` | *"It bends the same way."* | *"It bends space all the same."* |
| `level_02_01_init_manual_entry` | *"Two ships, one origin; bend near the start."* | *"Two ships, one origin. Bend near the start."* |
| `sector_wire_03`, `_10`, `_18` | straight quotes | typographic quotes (‘ ’, “ ”), as Global already uses |

`sector_wire_01` (*"FIRST HIRE IN 11 YEARS"*) stays: it echoes 03_06's manual on purpose.

### Spoken

| Key | Current | Fix |
|---|---|---|
| `level_01_04_complete_02` | *"…sent a thank you note…"* | *"…sent a thank-you note…"* — spelling only; regenerate only if the voice reads it differently. |
| `level_03_06_init_02` | *"Every broken body in the sector between us and them."* | *"…in the sector is between us and them."* — missing verb. |
| `level_01_02_complete_03` | *"Fuel for the launch, none after. The ledger is happy."* | Repeats 01_01's *"Fuel for the launch. After that, the field flies it."* one job later; rewrite, e.g. *"The star did the work. The ledger is happy."* |
| `level_03_03_complete_02` | *"I ticked "other"."* | typographic quotes; text only, no clip. |

### Leave as is

- *"Strait & Narrow are moving…"* — plural for a company is standard British, and the strings are
  en-GB. *"Slightly Used Stars is…"* reads as one name; both are fine.
- *"Mark it delivered to the general vicinity."* — grammatical, and funnier than the alternative.
- *"I'm Jim."* — the one contraction is the human beat; keep it.

### Spelling policy

en-GB (*licence*, *litre*, *colour*). Do not mix *licence* with *license*.

## Answers to the review questions

- **A revenue goal to unlock chapters?** No. Chapters gate by solve order
  ([chapters](../design/chapters.md) §Rules); money is flavour and the score is entropy left. A revenue
  gate adds a second number and slides toward the management layer the vision excludes
  ([vision](../design/vision.md) §5, §8). Narrate the "earned" feeling instead.
- **Reusing star reactions?** Yes, as change 6: one pool, played the first time per band.
- **Receipt grammar variation?** Dropped: the deadpan template is the voice.

## Leave alone

The manual as a second voice, *"The field remembers every wrap,"* the damage-in-the-bodies conceit, the
absurd client names, and the unresolved reading. They are the script's identity.
