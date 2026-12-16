using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] public Data data;

    public float BPM;
    [SerializeField] private int introTrackBeatsUntilLoop;
    [SerializeField] private int mainTrackBeatsUntilLoop;
    private int currentTrackBeatsUntilLoop;
    private float beatLength;
    private float timer;
    public int beats = -2;
    private float introTrackStart;
    private float mainTrackStart;
    public bool playing = false;
    [SerializeField] private AudioSource singleBeat;
    [SerializeField] private AudioSource introTrack;
    [SerializeField] private AudioSource mainTrack;
    public bool playingMainTrack = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTrackBeatsUntilLoop = introTrackBeatsUntilLoop;
        beatLength = 60 / BPM;
        /*timer = data.timer;
        if (data.passedIntro)
        {
            playingMainTrack = true;
            currentTrackBeatsUntilLoop = mainTrackBeatsUntilLoop;
            mainTrack.time = timer;
        }
        else
        {
            introTrack.time = timer;
        }*/
    }

    // Update is called once per frame
    void Update()
    {
        if (timer >= beatLength)
        {
            timer -= beatLength;
            //singleBeat.Play();
            beats++;
            Debug.Log(beats);
            if (beats == currentTrackBeatsUntilLoop)
            {
                beats = 0;
                data.timer = 0;
            }
        }
        if (beats == 0)
        {
            if (playingMainTrack && (introTrack.time >= 3 || introTrack.time == 0) && (mainTrack.time > 3 || mainTrack.time == 0))
            {
                currentTrackBeatsUntilLoop = mainTrackBeatsUntilLoop;
                mainTrack.Play();
                data.passedIntro = true;
            }
            else if (!playingMainTrack && (introTrack.time > 3 || introTrack.time == 0))
            {
                introTrack.Play();
            }
        }
        if (beats == -1)
        {
            playing = true;
        }
        timer += Time.deltaTime;
        data.timer += Time.deltaTime;
    }
}
