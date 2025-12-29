using UnityEngine;

public class PlayerThruster : MonoBehaviour
{
    public float thrust = 6f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Only horizontal control (A / D)
        float x = Input.GetAxisRaw("Horizontal");

        rb.AddForce(new Vector2(x * thrust, 0f));
    }
}