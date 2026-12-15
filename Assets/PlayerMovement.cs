using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float laneDistance = 3f;
    public float jumpForce = 7f;
    private int currentLane = 1; // 0 = Left, 1 = Center, 2 = Right
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void MoveLeft()
    {
        if (currentLane > 0)
        {
            currentLane--;
            transform.position += Vector3.left * laneDistance;
        }
    }

    public void MoveRight()
    {
        if (currentLane < 2)
        {
            currentLane++;
            transform.position += Vector3.right * laneDistance;
        }
    }

    public void Jump()
    {
        if (Mathf.Abs(rb.linearVelocity.y) < 0.001f)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    public void Slide()
    {
        // Optional: Add sliding behavior
        Debug.Log("Slide!");
    }

    void Update()
    {
        transform.Translate(Vector3.forward * 5f * Time.deltaTime); // auto-run
    }
}
