using UnityEngine;

public class Pipe : MonoBehaviour
{
    public float speed;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 15f);
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = -speed;
    }
}
