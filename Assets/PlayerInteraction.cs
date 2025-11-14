using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private int cropCount = 0;

    private Animator animator;
    private Rigidbody2D rb;

    [Header("Hurt Settings")]
    [SerializeField] private float recoilForce = 4f;
    [SerializeField] private float hurtDuration = 0.3f;
    private bool isHurting = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ======= 6.a Monster Hurt =======
        if (collision.collider.CompareTag("Enemy") && !isHurting)
        {
            Debug.Log("Player is hurt!");
            StartCoroutine(HurtState(collision.collider.transform));
        }
    }

    private System.Collections.IEnumerator HurtState(Transform enemy)
    {
        isHurting = true;

        // Aktifkan animasi hurt
        animator.SetBool("isHurt", true);
        animator.SetBool("isRunning", false);
        animator.SetBool("isWalking", false);

        // Recoil effect (dorong player menjauh)
        Vector2 recoilDir = (transform.position - enemy.position).normalized;
        rb.AddForce(recoilDir * recoilForce, ForceMode2D.Impulse);

        // Tunggu
        yield return new WaitForSeconds(hurtDuration);

        // Matikan animasi hurt
        animator.SetBool("isHurt", false);

        isHurting = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ======= 6.c Animal =======
        if (other.CompareTag("Animal"))
        {
            Debug.Log("MOO");
        }

        // ======= 6.b Crop =======
        if (other.CompareTag("Crop"))
        {
            cropCount++;
            Debug.Log("Crop harvested: " + cropCount);

            Destroy(other.gameObject);
        }
    }
}
