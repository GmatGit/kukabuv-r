using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] Slider muzsikaSlider;
    [SerializeField] Slider pofazasSlider;
    [SerializeField] Slider fovSlider;
    [SerializeField] Slider sensiSlider;

    private PlayerController playerController;

    void Start()
    {
        Debug.Log("OptionsManager Start method called.");

        // Load saved values
        LoadPreferences();

        // Add listeners to sliders
        if (muzsikaSlider != null)
        {
            muzsikaSlider.onValueChanged.AddListener(SetMuzsika);
        }
        else
        {
            Debug.LogWarning("muzsikaSlider is not assigned.");
        }

        if (pofazasSlider != null)
        {
            pofazasSlider.onValueChanged.AddListener(SetPofazas);
        }
        else
        {
            Debug.LogWarning("pofazasSlider is not assigned.");
        }

        if (fovSlider != null)
        {
            fovSlider.onValueChanged.AddListener(SetFOV);
        }
        else
        {
            Debug.LogWarning("fovSlider is not assigned.");
        }

        if (sensiSlider != null)
        {
            sensiSlider.onValueChanged.AddListener(SetSensitivity);
        }
        else
        {
            Debug.LogWarning("sensiSlider is not assigned.");
        }

        // Find PlayerController if a player is present in the scene
        playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            // Apply the saved sensitivity to the PlayerController
            float savedSensi = PlayerPrefs.GetFloat("Sensitivity", 100f); // Default to 100
            playerController.mouseSensitivity = savedSensi;
            Debug.Log("PlayerController found and sensitivity applied in Start method.");
        }
        else
        {
            Debug.LogWarning("PlayerController not found in Start method.");
        }
    }

    private void LoadPreferences()
    {
        if (muzsikaSlider != null)
        {
            float savedMuzsika = PlayerPrefs.GetFloat("muzsikaParam", 0);
            muzsikaSlider.value = savedMuzsika;
            SetMuzsika(savedMuzsika);
        }
        else
        {
            Debug.LogWarning("muzsikaSlider is not assigned.");
        }

        if (pofazasSlider != null)
        {
            float savedPofazas = PlayerPrefs.GetFloat("pofazas_hangokParam", 0);
            pofazasSlider.value = savedPofazas;
            SetPofazas(savedPofazas);
        }
        else
        {
            Debug.LogWarning("pofazasSlider is not assigned.");
        }

        if (fovSlider != null)
        {
            float savedFOV = PlayerPrefs.GetFloat("FOV", 60f);
            fovSlider.value = savedFOV;
            SetFOV(savedFOV);
        }
        else
        {
            Debug.LogWarning("fovSlider is not assigned.");
        }

        if (sensiSlider != null)
        {
            float savedSensi = PlayerPrefs.GetFloat("Sensitivity", 0.2f);
            sensiSlider.value = savedSensi;
            SetSensitivity(savedSensi);
        }
        else
        {
            Debug.LogWarning("sensiSlider is not assigned.");
        }
    }

    public void SetMuzsika(float volume)
    {
        if (volume == -35)
        {
            audioMixer.SetFloat("muzsikaParam", -80);
        }
        else
        {
            audioMixer.SetFloat("muzsikaParam", volume);
        }
        PlayerPrefs.SetFloat("muzsikaParam", volume);
        PlayerPrefs.Save();
        Debug.Log($"Muzsika volume set to {volume}");
    }

    public void SetPofazas(float volume)
    {
        if (volume == -35)
        {
            audioMixer.SetFloat("pofazas_hangokParam", -80);
        }
        else
        {
            audioMixer.SetFloat("pofazas_hangokParam", volume);
        }
        PlayerPrefs.SetFloat("pofazas_hangokParam", volume);
        PlayerPrefs.Save();
        Debug.Log($"Pofazas volume set to {volume}");
    }

    public void SetFOV(float value)
    {
        if (Camera.main != null)
        {
            Camera.main.fieldOfView = value;
            PlayerPrefs.SetFloat("FOV", value);
            PlayerPrefs.Save();
            Debug.Log($"FOV set to {value}");
        }
        else
        {
            Debug.LogWarning("No main camera found to set FOV.");
        }
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
        PlayerPrefs.Save();
        Debug.Log($"Sensitivity set to {value}");

        if (playerController != null)
        {
            playerController.mouseSensitivity = value;
        }
    }
}
