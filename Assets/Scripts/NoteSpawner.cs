using UnityEngine;

public class NoteSpawner : MonoBehaviour
{

    // my fields
    public GameObject notePrefab;
    public Conductor conductor;
    private GameObject note;
    private double noteTimeDue;
    public float scrollSpeed = 3f;
    public float hitLineY = -4f;

    void Start()
    {
        double secondsPerBeat = 60.0 / conductor.bpm;               // calcs secs per beat
        noteTimeDue = conductor.offset + 8 * secondsPerBeat;        // calcs the time of beat 8
        note = Instantiate(notePrefab, new Vector3(-3, 6, 0), Quaternion.identity);
    }

    void Update()
    {
        double timeRemaining = noteTimeDue - conductor.SongTime;
        float y = hitLineY + ((float)timeRemaining * scrollSpeed);
        note.transform.position = new Vector3(-3f, y, 0f);
    }
    
}