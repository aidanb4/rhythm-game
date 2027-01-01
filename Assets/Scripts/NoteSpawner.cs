using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;

public class NoteSpawner : MonoBehaviour
{

    // my fields
    public GameObject notePrefab;
    public Conductor conductor;
    public float scrollSpeed = 3f;
    public float hitLineY = -4f;
    public float destroyY = -5.5f;
    public TMP_Text scoreText;
    private List<NoteData> notes = new List<NoteData>();         // storing NoteData class in the list
    private NoteJudge judge = new NoteJudge();    // one judge to keep track of the entire song's scoring

    void Start()
    {

        // add a note 
        for (int i = 11; i <= 256; i += 4)
        {
            notes.Add(new NoteData {lane = 1, hitBeat = i});
        }

        // add a note 
        for (int i = 10; i <= 256; i += 4)
        {
            notes.Add(new NoteData {lane = 2, hitBeat = i});
        }

        // add a note 
        for (int i = 9; i <= 256; i += 4)
        {
            notes.Add(new NoteData {lane = 3, hitBeat = i});
        }

        // add a note 
        for (int i = 8; i <= 256; i += 4)
        {
            notes.Add(new NoteData {lane = 4, hitBeat = i});
        }

        double secondsPerBeat = 60.0 / conductor.bpm;               // calcs secs per beat
        
        foreach (NoteData noteData in notes)
        {
            // calcs when the note should be hit
            noteData.hitTime = conductor.offset + (noteData.hitBeat * secondsPerBeat);

            // calc the x position based on lane
            float x = GetLaneX(noteData.lane);

            // instantiate line
            noteData.noteObject = Instantiate(notePrefab, new Vector3(x, 6, 0), Quaternion.identity);
        }

    }

    void Update()
    {
        // start from last position and walk back to 0
        for (int i = notes.Count - 1; i >= 0; i--)
        {
            // get the note at the current index
            NoteData noteData = notes[i];
            // calc how much time left until note should be hit
            double timeRemaining = noteData.hitTime - conductor.SongTime;
            // calc the x position based on lane
            float x = GetLaneX(noteData.lane);
            // calc the y position based on time remaining and scroll speed
            float y = hitLineY + ((float)timeRemaining * scrollSpeed);
            // calc timing error in millisecs
            double errorMs = (conductor.SongTime - noteData.hitTime) * 1000.0;
            // update note's pos in game
            noteData.noteObject.transform.position = new Vector3(x, y, 0f);

            // check if the note is past the hit window and hasnt already been marked as missed
            if (errorMs > NoteJudge.HitWindowMs && !noteData.isMissed)
            {
                // mark this note as missed so it cant be judged again
                noteData.isMissed = true;
                // send the miss to NoteJudge and get the grade
                string grade = judge.JudgeMiss();
                // update the score display in game
                scoreText.text = "Score: " + judge.TotalScore;
                // print the grade abd current total score
                Debug.Log(grade + " | Score: " + judge.TotalScore);
            }

            if (y <= destroyY)
            {
                // destroy note's gameobject
                Destroy(noteData.noteObject);
                // remove note's date from the list
                notes.RemoveAt(i);
                continue;
            }
        }

        // key check for a key
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            // means "judge a press in lane 1"
            HandlePress(1);
        }

        // key check for s key
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            // means "judge a press in lane 2"
            HandlePress(2);
        }

        // key check for ; key
        if (Keyboard.current.semicolonKey.wasPressedThisFrame)
        {
            // means "judge a press in lane 3"
            HandlePress(3);
        }

        // key check for ' key
        if (Keyboard.current.quoteKey.wasPressedThisFrame)
        {
            // means "judge a press in lane 4"
            HandlePress(4);
        }
    }

    float GetLaneX(int lane)
    {
        return (lane * 2f) - 5f;
    }

    void HandlePress(int lane)
    {
        // loop forward thru notes
        for (int i = 0; i < notes.Count; i++)
        {
            // get the current note
            NoteData noteData = notes[i];

            // skip notes that r not in the pressed lane or missed
            if (noteData.lane != lane || noteData.isMissed)
            {
                continue;
            }

            // calc timing error in millisecs
            double errorMs = (conductor.SongTime - noteData.hitTime) * 1000.0;

            // check if the note is within the hit window
            if (System.Math.Abs(errorMs) <= NoteJudge.HitWindowMs)
            {
                // send the timing error to NoteJudge and get grade
                string grade = judge.JudgeHit(errorMs);

                // update the score display in game
                scoreText.text = "Score: " + judge.TotalScore;

                // print the lane, grade, and current total score
                Debug.Log("Lane " + noteData.lane + ": " + grade + " | Score: " + judge.TotalScore);

                // destroy the note's GameObject
                Destroy(noteData.noteObject);

                // remove the note's data from the list
                notes.RemoveAt(i);

                // stop searching after finding a valid note
                return;
            }
        }
    }
}