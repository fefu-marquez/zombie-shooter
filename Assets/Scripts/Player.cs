using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Player : MonoBehaviour
{
    public float speed = 5f;

    public InputActionReference move;
    public InputActionReference shoot;
    public InputActionReference aim;
    public GameObject bulletPrefab;
    public Transform bulletSpawnOrigin;
    public float fireCooldown = 0.2f;

    public TextMeshProUGUI scoreText;
    private int score = 0;
    public int Score => score;

    private Rigidbody2D rb;
    private Vector2 aimingDirection = Vector2.left;
    private Vector2 facingDirection
    {
        get => new Vector2(aimingDirection.x, 0);
    }
    private float fireCooldownTimer = 0f;
    private Animator animator;

    public void AddScore(int points)
    {
        score += points;
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        fireCooldownTimer -= Time.deltaTime;
        if (shoot.action.IsPressed() && fireCooldownTimer <= 0f)
        {
            Shoot();
            fireCooldownTimer = fireCooldown;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        Vector2 direction = move.action.ReadValue<Vector2>();

        if (direction != Vector2.zero)
        {
            SetAnimationWalk();
            aimingDirection = direction;
        }
        else
        {
            ResetAnimationWalk();
        }

        FlipSprite();

        rb.linearVelocity = direction * speed;
    }

    private void FlipSprite()
    {
        if (facingDirection.x != 0)
        {
            transform.localScale = new Vector3(-Mathf.Sign(facingDirection.x), 1, 1);
        }
    }

    private void SetAnimationWalk()
    {
        animator.SetBool("IsWalking", true);
    }

    private void ResetAnimationWalk()
    {
        animator.SetBool("IsWalking", false);
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnOrigin.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().direction = aimingDirection;
    }
}
