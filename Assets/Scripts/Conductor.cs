using UnityEngine;

public class Conductor : MonoBehaviour
{

    public AudioSource music;           // audio source that plays the song
    public float startDelay = 2f;       // 2 seconds to wait b4 starting
    public float bpm = 120.12f;         // bpm for Vox. Rev. is 120.12
    public float offset = 0.024f;       // offset for Vox. Rev. is 0.024s
    private double songStartTime;       // private since only the script sets it
    private int lastLoggedBeat = -1;    // remembers the last beat that was logged (-1 bc song begins bit b4 beat 0)
    public double SongTime {get; private set;}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        songStartTime = AudioSettings.dspTime + startDelay;     // calculates when the song should start
        music.PlayScheduled(songStartTime);                     // schedules the music to play @ that time
    }

    // Update is called once per frame
    void Update()
    {
        SongTime = AudioSettings.dspTime - songStartTime;           // calculates seconds passed relative to the song start
        double secondsPerBeat = 60.0 / bpm;                                // calcs how long each beat lasts
        double beat = (SongTime - offset) / secondsPerBeat;         // calcs current pos in song in beats (accounting for 24ms offset)

        int currentBeat = Mathf.FloorToInt((float)beat);            // converts beat position into a whole number beat

        if (currentBeat != lastLoggedBeat)                          // checks whether the current beat is diff from the last logged beat
        {
            //Debug.Log(currentBeat);                                 // prints current beat number in the console
            lastLoggedBeat = currentBeat;                           // updates remembered beat so it wont be logged again every frame
        }
    }
}
