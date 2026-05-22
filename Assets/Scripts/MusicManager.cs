using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [Header("Random Zenék")]
    [SerializeField] AudioClip[] zenek;
    private AudioSource[] audioSources;

    // Start is called before the first frame update
    void Start()
    {
        audioSources = GetComponents<AudioSource>();
        audioSources[0].clip = zenek[Random.Range(0, zenek.Length)];
        audioSources[0].Play();
    }

    public void PlayWarning()
    {
        audioSources[0].Pause();
        audioSources[1].Play();
    }

    public void StopWarning()
    {
        audioSources[1].Stop();
        audioSources[0].UnPause();
    }
}
