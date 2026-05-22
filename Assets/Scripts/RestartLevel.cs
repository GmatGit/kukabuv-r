using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RestartLevel : MonoBehaviour
{
    private Button restartButton;
    private void Start()
    {
        restartButton = GetComponent<Button>();
        restartButton.onClick.AddListener(() => SceneController.RestartScene());
    }
}