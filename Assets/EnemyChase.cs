using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private float chaseRange = 20f;         // radius detect player
    [SerializeField] private float returnRange = 40f;        // kalau player > ini, musuh balik
    [SerializeField] private float moveSpeed = 3f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 originPosition; // posisi awal musuh

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        originPosition = transform.position; // simpan posisi awal
    }

    private void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float distanceToOrigin = Vector2.Distance(transform.position, originPosition);

        // Player dalam jarak chase → kejar
        if (distanceToPlayer <= chaseRange)
        {
            ChasePlayer();
        }
        // Player sudah kabur jauh → balik ke tempat semula
        else if (distanceToPlayer > returnRange)
        {
            ReturnToOrigin();
        }
        // Sudah balik → idle
        else if (distanceToOrigin < 0.1f)
        {
            Idle();
        }
        else
        {
            ReturnToOrigin();
        }
    }

    private void ChasePlayer()
    {
        MoveTowards(player.position);
        animator.SetBool("isWalking", true);
    }

    private void ReturnToOrigin()
    {
        MoveTowards(originPosition);
        animator.SetBool("isWalking", true);
    }

    private void Idle()
    {
        rb.velocity = Vector2.zero;
        animator.SetBool("isWalking", false);
    }

    private void MoveTowards(Vector2 target)
    {
        Vector2 direction = (target - (Vector2)transform.position).normalized;
        rb.velocity = direction * moveSpeed;
    }
}
