using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private Vector2 input;
    private float lastNonZeroX = 1f;   // buat flip

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        ReadInput();
        UpdateAnimation();
        UpdateFlip();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void ReadInput()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        if (input.x != 0)
            lastNonZeroX = input.x;
    }

    private void MovePlayer()
    {
        Vector2 move = input.normalized * speed;
        rb.MovePosition(rb.position + move * Time.fixedDeltaTime);
    }

    private void UpdateAnimation()
    {
        bool isRunning = (input.x != 0 || input.y != 0);
        animator.SetBool("isRunning", isRunning);
    }

    private void UpdateFlip()
    {
        if (lastNonZeroX > 0)
            spriteRenderer.flipX = false;  // kanan
        else if (lastNonZeroX < 0)
            spriteRenderer.flipX = true;   // kiri
    }
}
