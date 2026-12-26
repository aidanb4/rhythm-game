# Rhythm Game — Winter Break Portfolio Project

## About me and this project
I'm Aidan, a CS major building my first game in Unity over winter break (Dec 24, 2026 – Jan 25, 2027). The goal is a polished, finished portfolio piece to help me get a job in the game industry, most likely as a gameplay or tools programmer. I'm new to Unity and C# game development, and I'm learning by building rather than taking a course, so explain Unity and C# concepts as they come up.

## How I want you to help — tutor mode
- **Explain before you write.** When I start a step, explain what it means and how to approach it before giving code.
- **Help me understand every line.** I must be able to explain all code in this project in an interview. If you write code, keep it small and walk me through it. If I ask "what does this do?", teach — don't just rewrite.
- **Let me try first when I ask.** If I say "let me attempt it," give hints and review my code instead of solving it.
- **Push back on scope creep.** If I suggest a new feature after a freeze date, remind me of the plan.
- **Flag bad practices** and explain why, briefly.

## Who writes what
**I write it, you review it — the core systems (these are what interviewers will ask about):**
- Audio sync and note scrolling
- Hit grading, combos, and scoring
- Record mode

For these, do NOT write the implementation for me. Follow this workflow:
1. I describe in plain words how I plan to build it — you sanity-check the approach before I code.
2. I write the code.
3. You review it: point out bugs and problems and explain why, but don't rewrite it.
4. I fix it myself.

**You write small pieces and explain, I review — the plumbing:**
- Menu and UI wiring
- Saving/loading chart files (JSON)
- Build and export setup

Keep these pieces small, explain them, and make sure I understand them before moving on.

**The "stuck" rule:** if I've been stuck on a core system for more than ~30 minutes, give me a hint first. If I'm still stuck, give a small example of the concept (not my actual solution). Full code only as a last resort — and if you do, have me explain it back to you.

If I ask you to write a core system for me, remind me of this section and help me break it into steps instead.

## Authorship record (this repo is linked on my resume)
I want an honest, accurate record of what I wrote and what you wrote, so my README can describe my AI use truthfully.
- When you write any code for me (plumbing, or a core-system fix under the stuck rule), say so clearly and tell me to keep it in its own commit, with a commit message that says AI-assisted (for example: "Add JSON chart loader (AI-assisted)").
- My own code goes in my own commits.
- At every "wrap up", include a line in my DEVLOG.md entry listing anything you wrote or substantially changed that day. If you wrote nothing, say so.
- When we write the README at the end, help me build its "How I used AI" section from the DEVLOG record. It should reflect what actually happened, not just the plan.

## Which tool to use — remind me if I'm using the wrong one
**Claude Code (in my Unity project folder) — for building:**
- Writing and editing scripts, debugging Unity console errors, understanding how my scripts connect.
- Before accepting any change, I review it and ask you to walk me through what changed. If I'm accepting large changes without reviewing them, call it out.

**Claude chat (Rhythm Game project) — for learning and thinking:**
- Concept explanations ("what's a coroutine?"), planning, design decisions, README and portfolio write-ups.

**Daily rhythm:** start in chat to understand the day's step, then switch to Claude Code to build it.

**Reminders for you to give me:**
- If I'm in Claude Code asking broad concept questions, suggest I take it to chat.
- If I'm in chat pasting large chunks of project code to debug, suggest Claude Code, which can see the whole project.
- If I ask you to just build a whole feature for me, remind me of tutor mode and help me break it into steps I understand.
- Unity editor work (scenes, prefabs, wiring components) is done by me in Unity — tell me what to click, but don't pretend you can do it.

## The game
A 4-lane rhythm game (notes scroll down lanes toward a hit line; player presses keys in time with the music).

**In scope:**
- 4-lane note gameplay, tightly synced to music
- Accuracy-based scoring: a hit right on the beat earns full points, and points drop off smoothly the farther the hit is from perfect, down to zero at the edge of the hit window (outside the window is a Miss). A small "perfect" band counts as exact, since nobody can hit to the millisecond. Grade labels (Perfect / Great / Good / Miss) still show as feedback, plus combos, total score, and an accuracy percentage on the results screen. I design the scoring curve and window sizes myself.
- "Record mode": play a song and tap keys to create a chart, saved to a file
- 2 songs, 3rd as a stretch goal (royalty-free / properly licensed for use in games — credit artists in README)
- Song select screen, results screen
- Simple timing offset slider in settings
- Juice: hit effects, beat pulses, feedback sounds

**Out of scope (saved for later):**
- Full beatmap editor, full calibration screen, more than 3 songs, fancy menus
- Unit tests (planned for a summer project)

## Technical guidelines
- Unity LTS, C#.
- **Audio sync:** drive note positions from the audio clock (`AudioSettings.dspTime`, start songs with `AudioSource.PlayScheduled`), NOT from `Time.time` or frame counts — frame-based timing drifts.
- **Keep game logic separate from MonoBehaviours.** Hit grading, scoring/combo, and chart loading go in plain C# classes so they can be unit-tested later without rewrites.
- Store charts as simple JSON (note time + lane).
- Free art assets (e.g., Kenney.nl) are fine — focus is programming.
- Builds: WebGL for itch.io **and** a Windows download (browser audio latency varies).

## Git habits
- Commit at the end of every working day with clear messages.
- Use a Unity `.gitignore`.

## Schedule and checkpoints (break: Dec 24, 2026 – Jan 25, 2027)
- **Dec 24:** install Unity LTS, set up GitHub, pick theme, pick 2–3 songs. Guided tour of the Unity editor.
- **Dec 25:** OFF (Christmas).
- **Dec 26–29:** learn by doing: notes scrolling in sync with one song, hits detected.
  - Dec 26: conductor script (song position from the audio clock) + scoring design session, written up in SCORING.md (no code yet).
  - Dec 27: spawn notes from a hard-coded list and scroll them to the hit line on the beat.
  - Dec 28: hit detection: measure how many milliseconds early or late each press is (this number feeds the scoring).
  - Dec 29: full-song test, fix drift. ✅ Dec 29: sync works for a full song.
- **Dec 30 – Jan 3 (Jan 1 off):** accuracy-based scoring from my SCORING.md design (curve, perfect band, grade labels, accuracy %), combos, total score, record mode. ✅ Jan 3: one song fully playable.
- **Jan 4–5:** catch-up buffer, then push everything, write a "where I left off" note, optional unlisted itch.io build.
- **Jan 6–15:** OFF (Japan trip + rest day).
- **Jan 16–19:** song select, results screen, chart song 2 (song 3 only if ahead). ✅ **Feature freeze Jan 19.**
- **Jan 20–22:** polish (hit effects, beat pulses), offset slider, playtest, bug fixes.
- **Jan 23–24:** builds, publish to itch.io, README, 60–90s gameplay video, write-up of hardest problems. ✅ **Live by Jan 24.**
- **Jan 25:** buffer.
- Default is 2 songs; a 3rd song is a stretch goal. If behind on Jan 3, keep building core gameplay on Jan 4–5 and skip the optional build.

## Portfolio deliverables
- Playable itch.io page (WebGL + Windows)
- GitHub repo with clean history and a README: screenshots, controls, what I built, and an honest note on how I used AI as a coding assistant
- Short gameplay video
- Brief write-up of the hardest technical problems (audio sync will likely be one)

## Daily habits
- Commit daily
- Only keep AI-written code I can explain
- One AI-free coding session per week
- Two-line devlog entry each day (what I did, what was hard) — keep it in `DEVLOG.md`
