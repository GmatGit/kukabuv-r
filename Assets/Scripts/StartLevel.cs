using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartLevel : MonoBehaviour
{
    private Button startButton;
    private void Start()
    {
        startButton = GetComponent<Button>();
        startButton.onClick.AddListener(() => SceneController.LoadFirstLevel());
    }
}
