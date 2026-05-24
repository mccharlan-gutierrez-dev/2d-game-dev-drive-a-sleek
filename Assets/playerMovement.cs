using UnityEngine;

public class playerMovement : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;
    public float jumpLeft;
    public GameObject gameOverPanel;

    float horizontal;
    Rigidbody2D rb;
    Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        animator.SetBool("isFalling", rb.linearVelocityY < -0.05f);

        if (Input.GetMouseButtonDown(0) && jumpLeft > 0)
        {
            rb.AddForceY(jumpForce,ForceMode2D.Impulse);
            jumpLeft--;
            animator.SetTrigger("jump");
            
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
    }

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("pipe"))
        {
            die();
        }
        if(collision.gameObject.CompareTag("Ground"))
        {
            jumpLeft = 3;
        }
    }
    public void die()
    {
        Destroy(gameObject);
        GameManger.checkHighScore();
        gameOverPanel.SetActive(true);
       
    }
}