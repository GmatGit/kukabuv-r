using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private PlayerInput playerInput;
    private Rigidbody rb;
    private AudioSource[] audioSources;
    private MusicManager musicManager;
    private Coroutine headshotCoroutine;
    private ParticleSystem tothSzeretet;

    private InputAction lookAction;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;
    private InputAction interactAction;
    private InputAction optionsAction;
    private InputAction nextAction;

    [Header("Behúzós")]
    [SerializeField] Transform orientation;
    [SerializeField] SpriteRenderer spriteRenderer;
    //[SerializeField] AudioSource audioSourcePick;
    //[SerializeField] AudioSource audioSourceMove;
    [SerializeField] Animator anim;
    [SerializeField] TextMeshProUGUI kidobottText;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] RawImage interakt;
    [SerializeField] GameObject optionsUI;
    [SerializeField] GameObject playerUI;
    [SerializeField] GameObject winnerUI;
    [SerializeField] GameObject warningUI;
    [SerializeField] GameObject infoUI;
    [SerializeField] GameObject tothUI;

    [Header("Tömbök")]
    [SerializeField] Sprite[] sprites;
    [SerializeField] AudioClip[] clipsDuma;
    [SerializeField] AudioClip[] clipsMove;


    private float xRotation;
    private float yRotation;
    private Camera cam;

    [Header("Gyorsaság, érzékenység")]
    public float mouseSensitivity;
    public float moveSpeed;
    public float sprintSpeed;
    public float crouchSpeed;
    public float moveAnimSpeed;
    public float sprintAnimSpeed;
    public float crouchAnimSpeed;
    public float jumpHeight;
    public float airMultiplier;
    public float playerHeight;
    public float crouchHeight;
    public float groundDrag;
    public float plusGravity;

    [Header("Tóth")]
    public int tothMax;

    private float currentSpeed;

    private bool isCrouching;

    private bool muanyag;
    private bool papir;
    private bool feher;
    private bool szines;

    [Header("Szemét UI")]
    public int kidobott;
    public int osszSzemet;
    private float timer;    

    [Header("Ground")]
    public LayerMask groundMask;
    private bool isGrounded;
    // Start is called before the first frame update
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        lookAction = playerInput.actions["Look"];
        jumpAction = playerInput.actions["Jump"];
        sprintAction = playerInput.actions["Sprint"];
        crouchAction = playerInput.actions["Crouch"];
        interactAction = playerInput.actions["Interact"];
        optionsAction = playerInput.actions["Options"];
        nextAction = playerInput.actions["Next"];

        cam = Camera.main;

        audioSources = GetComponents<AudioSource>();

        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        spriteRenderer.sprite = sprites[0];

        muanyag = false;
        papir = false;
        feher = false;
        szines = false;

        musicManager = GameObject.Find("Music Manager").GetComponent<MusicManager>();

        timer = 0;
        kidobott = 0;
        osszSzemet = GameObject.Find("Szemét").transform.childCount - tothMax;
        kidobottText.text = "Kidobott szemét: " + kidobott + "/" + osszSzemet;
        timerText.text = timer + "s";

        SceneController.SceneIndex();

        if (infoUI != null)
        {
            infoUI.SetActive(true);
            playerUI.SetActive(false);
            jumpAction.Disable();
            lookAction.Disable();
            crouchAction.Disable();
            sprintAction.Disable();
            interactAction.Disable();
            optionsAction.Disable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0;
        }
        else
        {
            Debug.LogWarning("infoUI is not assigned.");
            playerUI.SetActive(true);
            jumpAction.Enable();
            lookAction.Enable();
            crouchAction.Enable();
            sprintAction.Enable();
            interactAction.Enable();
            optionsAction.Enable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1;

        }
        if (tothUI != null)
        {
            tothUI.SetActive(false);
        }
        else
        {
            Debug.LogWarning("tothUI is not assigned.");
        }
        optionsUI.SetActive(false);
        warningUI.SetActive(false);
        winnerUI.SetActive(false);

        nextAction.Disable();

        tothSzeretet = GameObject.Find("TóthAlkoholistaPatrik")?.GetComponentInChildren<ParticleSystem>();

        if (tothSzeretet == null)
        {
            Debug.LogWarning("TothSzeretet GameObject is not found in the scene.");
        }
    }

    // Update is called once per frame
    private void Update()
    {
        Look();
        GroundCheck();
        SpeedControl();
        Jump();
        Sprint();
        Crouch();
        Interact();
        UI();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Look()
    {
        Vector2 lookRead = lookAction.ReadValue<Vector2>();
        float lookX = lookRead.x * mouseSensitivity;
        float lookY = lookRead.y * mouseSensitivity;

        yRotation += lookX;
        xRotation -= lookY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cam.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        orientation.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    private void Move()
    {
        Vector2 moveRead = moveAction.ReadValue<Vector2>();
        Vector3 moveDirection = orientation.forward * moveRead.y + orientation.right * moveRead.x;

        //rb.AddForce(currentSpeed * 10f * Time.fixedDeltaTime * moveDirection.normalized, ForceMode.Force);

        if (isGrounded)
        {
            rb.AddForce(moveDirection.normalized * currentSpeed * 10f, ForceMode.Force);
            
            if (moveDirection != Vector3.zero)
            {
                anim.SetBool("Mozog", true);
                if(!audioSources[2].isPlaying)
                {
                    audioSources[2].clip = clipsMove[0];
                    audioSources[2].Play();
                }
            }
            else
            {
                anim.SetBool("Mozog", false);
                audioSources[2].Stop();
            }
        }
        else
        {
            rb.AddForce(currentSpeed * 10f * airMultiplier * moveDirection.normalized, ForceMode.Force);
            rb.AddForce(Vector3.down * plusGravity, ForceMode.Acceleration);
            anim.SetBool("Mozog", false);
            audioSources[2].Stop();
        }

    }

    private void GroundCheck()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, playerHeight / 2 + 0.5f, groundMask);

        if (isGrounded)
        {
            rb.drag = groundDrag;
        }
        else
        {
            rb.drag = 0;
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0, rb.velocity.z);

        if (flatVel.magnitude > currentSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * currentSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        if (jumpAction.triggered && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
            audioSources[0].clip = clipsDuma[0];
            audioSources[0].Play();
        }
    }

    private void Sprint()
    {
        float sprintRead = sprintAction.ReadValue<float>();
        if (sprintRead > 0)
        {
            if (isCrouching)
            {
                transform.localScale = new Vector3(1, playerHeight / 2, 1);
                isCrouching = false;
            }
            currentSpeed = sprintSpeed;
            anim.speed = sprintAnimSpeed;
            audioSources[2].clip = clipsMove[1];
            if (!audioSources[2].isPlaying)
            {
                audioSources[2].Play();
            }
        }
        else
        {
            audioSources[2].clip = clipsMove[0];
            if (isCrouching)
            {
                currentSpeed = crouchSpeed;
                anim.speed = crouchAnimSpeed;
            }
            else
            {
                currentSpeed = moveSpeed;
                anim.speed = moveAnimSpeed;
            }
        }
    }

    private void Crouch()
    {
        if (crouchAction.triggered && isGrounded && currentSpeed != sprintSpeed)
        {
            if (!isCrouching)
            {
                transform.localScale = new Vector3(1, crouchHeight, 1);
                rb.AddForce(Vector3.down * plusGravity, ForceMode.Impulse);
                isCrouching = true;
                currentSpeed = crouchSpeed;
                anim.speed = crouchAnimSpeed;
            }
            else
            {
                transform.localScale = new Vector3(1, playerHeight / 2, 1);
                isCrouching = false;
                currentSpeed = moveSpeed;
                anim.speed = moveAnimSpeed;
            }
        }
    }

    private void Interact()
    {
        if (interactAction.triggered)
        {
            RaycastHit hit;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 2.5f))
            {
                if (!papir && !muanyag && !feher && !szines )
                {
                    int random = Random.Range(1, clipsDuma.Length);

                    switch (hit.collider.tag)
                    {
                        case "monyo":
                            Destroy(hit.collider.gameObject);
                            spriteRenderer.sprite = sprites[1];
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            muanyag = true;
                            break;
                        case "palinka":
                            Destroy(hit.collider.gameObject);
                            spriteRenderer.sprite = sprites[2];
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            feher = true;
                            break;
                        case "karton":
                            Destroy(hit.collider.gameObject);
                            spriteRenderer.sprite = sprites[3];
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            papir = true;
                            break;
                        case "konyv":
                            spriteRenderer.sprite = sprites[4];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            papir = true;
                            break;
                        case "cider":
                            spriteRenderer.sprite = sprites[5];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            szines = true;
                            break;
                        case "cider2":
                            spriteRenderer.sprite = sprites[6];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            feher = true;
                            break;
                        case "cola":
                            spriteRenderer.sprite = sprites[7];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            muanyag = true;
                            break;
                        case "kave":
                            spriteRenderer.sprite = sprites[8];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            muanyag = true;
                            break;
                        case "ogre":
                            spriteRenderer.sprite = sprites[9];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            szines = true;
                            break;
                        case "story":
                            spriteRenderer.sprite = sprites[10];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            papir = true;
                            break;
                        case "metropol":
                            spriteRenderer.sprite = sprites[11];
                            Destroy(hit.collider.gameObject);
                            audioSources[0].clip = clipsDuma[random];
                            audioSources[1].Play();
                            audioSources[0].Play();
                            papir = true;
                            break;
                        default:
                            StartCoroutine(Nope());
                            break;
                    }
                }
                else
                {
                    switch (hit.collider.tag)
                    {
                        case "papirkuka":
                            if (papir)
                            {
                                papir = false;
                                spriteRenderer.sprite = sprites[0];
                                audioSources[1].Play();
                                if (osszSzemet != kidobott)
                                {
                                    kidobott++;
                                }
                            }
                            else if (szines || feher || muanyag)
                            {
                                SceneController.LoadPokol();
                            }
                            break;
                        case "mukuka":
                            if (muanyag && osszSzemet != kidobott)
                            {
                                muanyag = false;
                                spriteRenderer.sprite = sprites[0];
                                audioSources[1].Play();
                                kidobott++;
                            }
                            else if (szines || feher || papir)
                            {
                                SceneController.LoadPokol();
                            }
                            break;
                        case "szineskuka":
                            if (szines && osszSzemet != kidobott)
                            {
                                szines = false;
                                spriteRenderer.sprite = sprites[0];
                                audioSources[1].Play();
                                kidobott++;
                            }
                            else if (papir || feher || muanyag)
                            {
                                SceneController.LoadPokol();
                            }
                            break;
                        case "feherkuka":
                            if (feher && osszSzemet != kidobott)
                            {
                                feher = false;
                                spriteRenderer.sprite = sprites[0];
                                audioSources[1].Play();
                                kidobott++;
                            }
                            else if (szines || papir || muanyag)
                            {
                                SceneController.LoadPokol();
                            }
                            break;
                        case "toth":
                            if ((muanyag || szines || feher) && tothMax > 0)
                            {
                                muanyag = false;
                                szines = false;
                                feher = false;
                                spriteRenderer.sprite = sprites[0];
                                audioSources[1].Play();
                                tothSzeretet.Play();
                                Debug.Log("Toth szeretet");
                                tothMax--;
                            }
                            else if (tothMax == 0 && !papir)
                            {
                                StartCoroutine(NopeToth());
                                StartCoroutine(Nope());
                            }
                            else
                            {
                                StartCoroutine(Nope());
                            }
                            break;
                        default:
                            StartCoroutine(Nope());
                            break;
                    }
                }
            }       
        }
    }

    private void UI()
    {
        if (kidobott != osszSzemet)
        {
            timer += Time.deltaTime;
            timerText.text = timer + "s";
        }
        else
        {
            kidobottText.color = Color.green;
            winnerUI.SetActive(true);
            nextAction.Enable();
        }
        kidobottText.text = "Kidobott szemét: " + kidobott + "/" + osszSzemet;

        if (optionsAction.triggered)
        {
            Options();
        }

        if (nextAction.triggered)
        {
            SceneController.LoadNextScene();
        }
    }

    public void Options()
    {
        if (!infoUI.activeSelf)
        {
            if (optionsUI.activeSelf)
            {
                jumpAction.Enable();
                lookAction.Enable();
                crouchAction.Enable();
                sprintAction.Enable();
                interactAction.Enable();
                optionsUI.SetActive(false);
                playerUI.SetActive(true);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Time.timeScale = 1;
            }
            else
            {
                jumpAction.Disable();
                lookAction.Disable();
                crouchAction.Disable();
                sprintAction.Disable();
                interactAction.Disable();
                playerUI.SetActive(false);
                optionsUI.SetActive(true);
                warningUI.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0;
            }
        }
    }

    IEnumerator Nope()
    {
        interakt.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        interakt.color = Color.white;
    }

    IEnumerator NopeToth()
    {
        tothUI.SetActive(true);
        yield return new WaitForSeconds(5f);
        tothUI.SetActive(false);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("playarea"))
        {
            warningUI.SetActive(true);
            playerUI.SetActive(false);
            optionsUI.SetActive(false);
            optionsAction.Disable();
            musicManager.PlayWarning();
            if (headshotCoroutine == null)
            {
                headshotCoroutine = StartCoroutine(Headshot());
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("playarea"))
        {
            warningUI.SetActive(false);
            if (Time.timeScale != 0)
            {
                playerUI.SetActive(true);
            }
            optionsAction.Enable();
            musicManager.StopWarning();
            if (headshotCoroutine != null)
            {
                StopCoroutine(headshotCoroutine);
                headshotCoroutine = null;
            }
        }

        if (other.CompareTag("tuz"))
        {
            Application.Quit();
        }

        if (other.CompareTag("otos"))
        {
            SceneController.LoadPlaccs();
        }
    }

    IEnumerator Headshot()
    {
        yield return new WaitForSeconds(10);
        SceneController.LoadHeadshot();
    }

    public void Info()
    {
        infoUI.SetActive(false);
        playerUI.SetActive(true);
        jumpAction.Enable();
        lookAction.Enable();
        crouchAction.Enable();
        sprintAction.Enable();
        interactAction.Enable();
        optionsAction.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1;
    }
}
