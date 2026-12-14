using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] footsteps;
    private int footstep;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void WalkSound()
    {
        CycleWalkSound();
        audioSource.PlayOneShot(footsteps[footstep]);
    }
    private void CycleWalkSound()
    {
        footstep = Random.Range(0, footsteps.Length);
    }
}
