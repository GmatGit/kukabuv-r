using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [Header("UI elemek")]
    [SerializeField] GameObject menuDefault;
    [SerializeField] GameObject menuCredits;
    [SerializeField] GameObject options;
    
    private void Start()
    {
        ShowDefault();
    }

    public void ShowCredits()
    {
        menuDefault.SetActive(false);
        menuCredits.SetActive(true);
    }

    public void ShowOptions()
    {
        menuDefault.SetActive(false);
        options.SetActive(true);
    }

    public void ShowDefault()
    {
        menuCredits.SetActive(false);
        options.SetActive(false);
        menuDefault.SetActive(true);
    }
}
