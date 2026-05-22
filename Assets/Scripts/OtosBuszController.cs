using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OtosBuszController : MonoBehaviour
{
    private PlayerController playerController;
    //private AudioSource audioSource;
    //private bool hasPlayedAudio = false;
    // Start is called before the first frame update
    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        //audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        /*if (playerController.otos == 5)
        {
            if (transform.position.y < 0)
            {
                transform.position += new Vector3(0, 200, 0) * Time.deltaTime;
            }
            else if (transform.position.y > -0.45)
            {
                transform.position -= new Vector3(200, 200, 0) * Time.deltaTime;
            }

            if (!hasPlayedAudio)
            {
                audioSource.Play();
                hasPlayedAudio = true;
            }
        }*/
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}

