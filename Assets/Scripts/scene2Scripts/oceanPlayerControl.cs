using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class oceanPlayerControl : MonoBehaviour
{
    public float playerSpeed = 5f;
    public float rotationSpeed = 720f;
    public float waterGravity = -1.5f;

    // monkey speech bubble
    public GameObject speechBubble;
    public float speechBubbleDelay = 3f;
    public GameObject[] bananaObjects; // Array to hold references to banana GameObjects

    public HealthBarUI healthBar; // Reference to the HealthBarUI script
    public GameObject confetti;

    private int bananaCount = 0; 
    public int totalBananas = 23; 
    public TextMeshProUGUI bananaText;

    public AudioClip bananaPickupSound;
    private AudioSource audioSource;


    public Transform movementCamera;
    public InputActionReference moveAction; // expects Vector2
    public InputActionReference jumpAction; // expects Button

    private CharacterController controller;
    private float verticalSpeed;
    private float startingXRotation;
    private float startingZRotation;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        startingXRotation = transform.eulerAngles.x;
        startingZRotation = transform.eulerAngles.z;
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }

    private void FixedUpdate()
    {   // How to use manul input (GetKeyDown Approach)
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Q down");
        }
        else if (Input.GetKeyUp(KeyCode.Q))
        {
            Debug.Log("Q up");
        }
    }


    void Start()
    {
        UpdateBananaUI();
        speechBubble.SetActive(true);
        Invoke(nameof(HideSpeechBubble),
            speechBubbleDelay);
        Invoke(nameof(showBananas), speechBubbleDelay);
    }

    
    void HideSpeechBubble()
    {
        speechBubble.SetActive(false);
    }

    void showBananas()
    {
        foreach (GameObject banana in bananaObjects)
        {
            banana.SetActive(true);
        }
    }



    void Update()
    {
  

        // 1. Read movement input (x: left/right, y: forward/backward).
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // 2. Use the camera's forward and right directions to move along the ground.
        Vector3 forward = movementCamera.forward;
        Vector3 right = movementCamera.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = right * input.x + forward * input.y;
        // Prevent faster movement along diagonals.
        move = Vector3.ClampMagnitude(move, 1f);

        // 3. Rotate the character toward the movement direction.
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            Vector3 targetEulerAngles = targetRotation.eulerAngles;

            targetRotation = Quaternion.Euler(
                startingXRotation,
                targetEulerAngles.y,
                startingZRotation);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // slow underwater gravity so the monkey settles back to the sea floor if it makes contact 
        // with a hill 
        verticalSpeed = waterGravity;
        Vector3 velocity = move * playerSpeed;
        velocity.y = verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
        
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectible"))
        {
            if (other.gameObject.CompareTag("Collectible"))
            {
                // Play the banana pickup sound
                if (bananaPickupSound != null && audioSource != null)
                {
                    audioSource.PlayOneShot(bananaPickupSound);
                }
            }
            
            other.gameObject.SetActive(false);
            bananaCount++;
            UpdateBananaUI();
            Debug.Log("Bananas collected: " + bananaCount + " / 23");

            healthBar.AddHealth(13f);

        }

        if (bananaCount >= 23)
        {
            healthBar.StopHealthBar();
            confetti.SetActive(true);
        }
    }

    void UpdateBananaUI() {
        if (bananaText != null) {
            int remainingBananas = Mathf.Max(0, totalBananas - bananaCount);
            bananaText.text = "Bananas Remaining: " + remainingBananas.ToString();
        }
    }

    

}