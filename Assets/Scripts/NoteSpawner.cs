using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class NoteSpawner : MonoBehaviour
{

    // my fields
    public GameObject notePrefab;
    public Conductor conductor;
    public float scrollSpeed = 3f;
    public float hitLineY = -4f;
    public float destroyY = -5.5f;
    private List<NoteData> notes = new List<NoteData>();         // storing NoteData class in the list

    void Start()
    {
        // lane 1 , beat 8
        notes.Add(new NoteData {lane = 1, hitBeat = 8});
        // lane 2 , beat 9
        notes.Add(new NoteData {lane = 2, hitBeat = 9});
        // lane 3 , beat 10
        notes.Add(new NoteData {lane = 3, hitBeat = 10});
        // lane 4 , beat 11
        notes.Add(new NoteData {lane = 4, hitBeat = 11});
        // lane 1 , beat 64
        notes.Add(new NoteData {lane = 1, hitBeat = 64});
        // lane 1 , beat 65
        notes.Add(new NoteData {lane = 1, hitBeat = 65});
        // lane 2 , beat 66
        notes.Add(new NoteData {lane = 2, hitBeat = 66});
        // lane 2 , beat 67
        notes.Add(new NoteData {lane = 2, hitBeat = 67});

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

            if (errorMs > 165.0)
            {
                // print the missed note's lane #
                Debug.Log("Miss! Lane: " + noteData.lane);

                // destroy the note's GameObject
                Destroy(noteData.noteObject);

                // remove the note's data from the list
                notes.RemoveAt(i);

                // skip rest of this iteration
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

            // skip notes that r not in the pressed lane
            if (noteData.lane != lane)
            {
                continue;
            }

            // calc timing error in millisecs
            double errorMs = (conductor.SongTime - noteData.hitTime) * 1000.0;

            // check if the note is within the 165ms hit window
            if (System.Math.Abs(errorMs) <= 165.0)
            {
                // determine whether the press was late or early
                string hitTiming = errorMs > 0 ? "late" : "early";

                // log the timing error
                Debug.Log("Lane " + noteData.lane + ": " + System.Math.Round(System.Math.Abs(errorMs)) + " ms " + hitTiming);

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