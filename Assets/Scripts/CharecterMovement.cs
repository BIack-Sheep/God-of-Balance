using UnityEngine;

public class CharecterMovement : MonoBehaviour
{
    public float speed;
    public Rigidbody rb;

    void Start()
    {
    }

    void Update()
    {
        float h = Input.GetAxis ("Horizontal");
        float v = Input.GetAxis ("Vertical");
        Vector3 movement = new Vector3(h * speed, rb.velocity.y, v * speed);
        rb.AddForce (movement);
    }
}
