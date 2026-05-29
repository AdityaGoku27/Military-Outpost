using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    public PlayerInputActions inputActions;
    private Camera mainCamera;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    private int maxHealth = 5;
    private int currentHealth;
    [SerializeField] AudioClip shootSound;
    private AudioSource audioSource;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputActions = new PlayerInputActions();
        mainCamera = Camera.main;
        currentHealth = maxHealth;
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        UIManager.Instance.UpdateHealth(currentHealth);
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Shoot.performed += Shoot;
    }

    private void OnDisable()
    {
        inputActions.Disable();
        inputActions.Player.Shoot.performed -= Shoot;
    }

    private void Update()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        RotateTowardsMouse();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void RotateTowardsMouse()
    {
        Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 direction = mousePosition - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.rotation = angle;
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        audioSource.PlayOneShot(shootSound);
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Vector2 shootDirection = firePoint.right;
        bullet.GetComponent<Bullet>().SetDirection(shootDirection);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        UIManager.Instance.UpdateHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        UIManager.Instance.GameOver();
        Time.timeScale = 0f;
        gameObject.SetActive(false);
    }
}
