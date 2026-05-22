using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KoviColorChanger : MonoBehaviour
{
    private TextMeshProUGUI kovi;
    private AudioSource audioSource;
    private PlayerController playerController;
    private bool hasPlayedAudio = false; // Flag to track if the audio has been played

    // Start is called before the first frame update
    void Start()
    {
        kovi = GetComponent<TextMeshProUGUI>();
        if (kovi == null)
        {
            Debug.LogError("TextMeshProUGUI component not found on the GameObject.");
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource component not found on the GameObject.");
        }

        GameObject playerObject = GameObject.Find("Player");
        if (playerObject != null)
        {
            playerController = playerObject.GetComponent<PlayerController>();
            if (playerController == null)
            {
                Debug.LogError("PlayerController component not found on the Player GameObject.");
            }
        }
        else
        {
            Debug.LogError("Player GameObject not found in the scene.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (kovi != null)
        {
            kovi.color = new Color(
                Mathf.Sin(Time.time) * 0.5f + 0.5f,
                Mathf.Sin(Time.time + 2) * 0.5f + 0.5f,
                Mathf.Sin(Time.time + 4) * 0.5f + 0.5f
            );
        }

        if (playerController != null && audioSource != null && !hasPlayedAudio)
        {
            if (playerController.kidobott == playerController.osszSzemet)
            {
                audioSource.Play();
                hasPlayedAudio = true; // Set the flag to true to prevent further playback
                Debug.Log("AudioSource is playing.");
            }
        }
    }
}