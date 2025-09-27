using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 90f;
    public float scaleSpeed = 1f;
    public float jumpForce = 5f;

    private Vector3 baseScale;
    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        baseScale = transform.localScale;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Movement with WASD
        float moveX = Input.GetAxis("Horizontal"); // A/D
        float moveZ = Input.GetAxis("Vertical");   // W/S
        Vector3 move = new Vector3(moveX, 0, moveZ) * moveSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);

        // Rotate Left (Q)
        if (Input.GetKey(KeyCode.Q))
        {
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime);
        }

        // Rotate Right (E)
        if (Input.GetKey(KeyCode.E))
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }

        // Scale Up (X)
        if (Input.GetKey(KeyCode.X))
        {
            transform.localScale += Vector3.one * scaleSpeed * Time.deltaTime;
        }

        // Scale Down (C)
        if (Input.GetKey(KeyCode.C))
        {
            transform.localScale -= Vector3.one * scaleSpeed * Time.deltaTime;
        }

        // Prevent scale from going too small or too big
        float minScale = 0.5f;
        float maxScale = 5f;

        transform.localScale = new Vector3(
            Mathf.Clamp(transform.localScale.x, minScale, maxScale),
            Mathf.Clamp(transform.localScale.y, minScale, maxScale),
            Mathf.Clamp(transform.localScale.z, minScale, maxScale)
        );

        // Jump with Spacebar
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    // Detect ground
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
