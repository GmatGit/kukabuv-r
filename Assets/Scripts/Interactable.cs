using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    [SerializeField] RawImage interakt;
    private Camera cam;
    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
        interakt.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        balKlikk();
    }

    private void balKlikk()
    {
        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 2.5f))
        {
            if (hit.collider.gameObject.layer == 7)
            {
                interakt.enabled = true;
            }
        }
        else
        {
            interakt.enabled = false;
        }
    }
}
