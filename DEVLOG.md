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

## 2026-12-30
Did: Finished hit detection (ms timing, ghost taps, misses, off-screen cleanup), passed a full-song sync test in four lanes, and added a stage background.
Hard: Seeing that return inside Update() would skip other notes and key checks, and separating counting a miss from deleting the note.
Claude wrote: the aKey check as an example and the rounding expression in the hit log.

## 2026-12-31
Did: Passed the full-song sync check and tested my timing (19 hits: about 12 ms early on average, 13 Sick, no large offset). Wrote the NoteJudge class.
Hard: Telling whether my early hits were a real offset, and handling misses without counting a note twice.
Claude wrote: the FullCombo property line and the signatures for JudgeHit and JudgeMiss; the logic was mine.

## 2027-01-01
Did: Connected NoteJudge to hits and misses, showed the score on screen and put the hit window in one place.
Hard: A NullReferenceException from the score text not being connected.
Claude wrote: the score display lines (using TMPro, the scoreText field and the update line).