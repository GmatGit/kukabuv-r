using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingSpinner : MonoBehaviour
{
    public float speed;
    private int random;
    private RawImage img;
    [SerializeField] Texture[] textures;
    void Start()
    {
        random = Random.Range(0, textures.Length);
        img = GetComponent<RawImage>();
        img.texture = textures[random];

    }

    void Update()
    {
        transform.Rotate(Vector3.up, speed * Time.deltaTime);
    }
}
