# Devlog

## 2026-12-24
Did: Set up Unity, Git and GitHub; picked my theme and two CC BY songs.
Hard: Learning Git and keeping generated files out of the repo.
Claude wrote: nothing.

## 2026-12-26
Did: Measured song timing (120.12 BPM, 0.024 s), built lanes, wrote the conductor.
Hard: Reading the waveform, an unassigned AudioSource, and logging each beat once.
Claude wrote: nothing (explanations and examples only).

## 2026-12-27
Did: Designed scoring (SCORING.md) and checked 120.12 BPM with a click track (30 ms off at 1:50, kept it).

didnt get much done today, will catch up on 12/28 and 12/29 if needed

Hard: Deciding the scoring rules and lining up the click track in Audacity.
Claude wrote: no code (it recapped my scoring decisions and reviewed SCORING.md).

## 2026-12-28
Did: Built NoteSpawner and NoteData; notes in four lanes scroll from song time and hit on the beat, including past 30 s.
Hard: Sharing values between scripts (local variables vs. class members) and turning a beat into a screen position.
Claude wrote: the notePrefab field declaration and a commit description; NoteSpawner logic was mine, with hints.

## 2026-12-29 to 12/30
Did: Added hit detection (A S ; ') with early/late timing in ms, ghost tapping and miss detection.
Hard: Finding the right note for a press, and seeing that return inside Update() would skip the other notes and key checks.
Claude wrote: the first lane key check (aKey) as an example, and the rounding expression in the hit log; the rest was mine, with hints.