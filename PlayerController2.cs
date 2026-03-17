using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController2 : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;
    private bool jump;
    public Vector3 respawnPosition;
    public float fallThreshold = -10f;
    private GameObject[] allPickups;

    void Start()
    {
        Debug.Log("Loaded 2nd scene");
        rb = GetComponent<Rigidbody>();
        count = 0;

        SetCountText();
        respawnPosition = transform.position;
        allPickups = GameObject.FindGameObjectsWithTag("Pickup");
    }


    void OnMove(InputValue movementValue)
    {
        Debug.Log("!!!!!!!!!!!!!!!using movement 2nd scene");
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void SetCountText(){
        countText.text = "Count: " + count.ToString();
    }


    void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = respawnPosition;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);

        if (transform.position.y < fallThreshold)
            {
                count = 0;
                SetCountText();
                foreach (GameObject pickup in allPickups)
                {
                    pickup.SetActive(true);
                }
                Respawn();
            }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Pickup")){
            other.gameObject.SetActive(false);
            count = count + 1;

            SetCountText();
        }
    }
}