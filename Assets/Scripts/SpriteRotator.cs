using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteRotator : MonoBehaviour
{
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void LateUpdate()
    {
        Vector3 cameraPos = cam.transform.position;
        cameraPos.y = transform.position.y;
        transform.LookAt(cameraPos);
        transform.Rotate(0, 180, 0);
    }
}
