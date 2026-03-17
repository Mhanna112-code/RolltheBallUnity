using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void LoadNextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            nextIndex = 0;

        SceneManager.LoadScene(nextIndex);
    }
}

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;
    private bool levelComplete = false;
    private bool jump;
    public Vector3 respawnPosition;
    public float fallThreshold = -10f;
    private GameObject[] allPickups;
    private GameManager gm;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        respawnPosition = transform.position;
        allPickups = GameObject.FindGameObjectsWithTag("Pickup");

        gm = FindObjectOfType<GameManager>(); // now we can reference it
    }
    
    void OnJump(InputValue jumpValue) { jump = jumpValue.isPressed; }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0, movementY);
        rb.AddForce(movement * speed);

        if (transform.position.y < fallThreshold)
        {
            count = 0;
            SetCountText();
            foreach (GameObject pickup in allPickups)
                pickup.SetActive(true);

            transform.position = respawnPosition;
            rb.linearVelocity = Vector3.zero;
        }

        if (jump)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jump = false;
        }

        // Check if all pickups collected
        if (count >= 4)
        {
            Debug.LogWarning("lEVEL COMPLETE?");
            levelComplete = true; // prevent multiple calls
            SceneManager.LoadScene(1);
        }
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pickup"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count;
    }
}