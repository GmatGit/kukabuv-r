using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuLevel : MonoBehaviour
{
    private Button menuButton;
    private void Start()
    {
        menuButton = GetComponent<Button>();
        menuButton.onClick.AddListener(() => SceneController.LoadMainMenu());
    }
}