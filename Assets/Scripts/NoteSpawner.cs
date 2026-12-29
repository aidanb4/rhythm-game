using UnityEngine;
using System.Collections.Generic;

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
            // update note's pos in game
            noteData.noteObject.transform.position = new Vector3(x, y, 0f);

            // if to destroy the note if it reaches or passes Y = destroyY
            if (y <= destroyY)
            {
                // removes noteObject from the scene
                Destroy(noteData.noteObject);
                // remove by position
                notes.RemoveAt(i);
            }
        }
    
    }

    float GetLaneX(int lane)
    {
        return (lane * 2f) - 5f;
    }

}