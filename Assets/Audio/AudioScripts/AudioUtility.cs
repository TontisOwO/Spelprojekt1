using System.Collections.Generic;
using UnityEngine;

public class AudioUtility
{
    public static AudioSource audioSource;
    public static Dictionary<string, AudioClip> tracks = new Dictionary<string, AudioClip>();

    public static void SetAudioSource(AudioSource source)
    {
        audioSource = source;
    }

    public static void AddTrack(string trackTitle, AudioClip trackClip)
    {
        tracks[trackTitle] = trackClip; // avoids a duplicate-key exception
    }

    public static void PlayTrack(string trackTitle)
    {
        if (tracks.ContainsKey(trackTitle))
        {
            audioSource.clip = tracks[trackTitle];
            audioSource.Play();
        }
        else
        {
            Debug.Log($"Track: {trackTitle} does not exist");
        }
    }
}