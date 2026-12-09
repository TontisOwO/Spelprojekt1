using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public float BPM;
    [SerializeField] private int introTrackBeatsUntilLoop;
    [SerializeField] private int mainTrackBeatsUntilLoop;
    private int currentBeatsUntilLoop;
    private float beatLength;
    private float timer;
    private int beats = -1;
    private float introTrackStart;
    private float mainTrackStart;
    public bool playing = false;
    [SerializeField] private AudioSource singleBeat;
    [SerializeField] private AudioSource introTrack;
    [SerializeField] private AudioSource mainTrack;
    [SerializeField] private GameObject mainTrackTrigger;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        beatLength = 60 / BPM;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= beatLength)
        {
            timer -= beatLength;
            //singleBeat.Play();
            beats++;
            Debug.Log(beats);
            if (beats == mainTrackBeatsUntilLoop)
            {
                beats = 0;
            }
        }
        if (beats == 0)
        {
            if (mainTrack.time >= mainTrackStart + 3)
            {
                Debug.Log("demo");
                mainTrack.time = mainTrackStart;
            }
            else if (mainTrack.time == 0)
            {
                mainTrack.Play();
                playing = true;
                timer -= Time.deltaTime;
            }
        }
    }
}
