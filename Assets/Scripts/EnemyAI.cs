using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 5f;
    private int enemyHealth = 3;

    private Transform player;
    private Rigidbody2D rb;
    private int giveDamage = 1;
    private bool canDamage = true;
    [SerializeField] private AudioClip deathSound;
    private AudioSource audioSource;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            return;
        }

        Vector2 direction = ((Vector2)player.position - rb.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    public void TakeDamage(int damage)
    {
        enemyHealth -= damage;

        if (enemyHealth <= 0)
        {
            GameManager.Instance.AddScore(100);
            audioSource.PlayOneShot(deathSound);
            Destroy(gameObject, 0.7f);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!canDamage)
        {
            return;
        }

        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();

        if (player != null)
        {
            player.TakeDamage(giveDamage);

            StartCoroutine(DamageCooldown());
        }
    }

    private System.Collections.IEnumerator DamageCooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(1f);
        canDamage = true;
    }
}
