using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ColorChanger : MonoBehaviour
{
    private Camera xdcamera;
    // Start is called before the first frame update
    void Start()
    {
        xdcamera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        xdcamera.backgroundColor = new Color(
            Mathf.Sin(Time.time) * 0.5f + 0.5f,
            Mathf.Sin(Time.time + 2) * 0.5f + 0.5f,
            Mathf.Sin(Time.time + 4) * 0.5f + 0.5f
        );
    }
}
