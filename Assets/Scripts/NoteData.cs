using UnityEngine;

public class NoteData
{
    public int lane;            // lanes 1-4
    public double hitBeat;     // the beat the note should be hit on
    public GameObject noteObject;   // the GameObject for this note
    public double hitTime;          // in seconds
    public bool isMissed = false;   // tracks whether this note was missed
}