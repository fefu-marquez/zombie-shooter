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
    public float fireCooldownWhileAiming = 1.0f;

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
    private GameObject aimingAt;
    private bool isAiming = false;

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

            if (isAiming)
            {
                fireCooldownTimer = fireCooldownWhileAiming;
            }
            else 
            {
                fireCooldownTimer = fireCooldown;
            }
        }

        if (aim.action.IsPressed())
        {
            isAiming = true;
            Aim();
        } else
        {
            isAiming = false;
            ResetAim();
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    { 
        Move();
    }

    void Move()
    {
        if (isAiming) return;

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

    void Aim()
    {
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsAiming", true);

        if (aimingAt == null)
        {
            GameObject zombie = FindClosestZombie();

            if (zombie != null)
            {
                zombie.GetComponent<Zombie>().SetAsBeingAimed();
                aimingAt = zombie;
            }
        }

        UpdateAim();
    }

    private void UpdateAim()
    {
        if (aimingAt == null) return;
        Vector2 direction = aimingAt.transform.position - transform.position;
        aimingDirection = direction.normalized;

        FlipSprite();
    }

    void ResetAim()
    {
        animator.SetBool("IsAiming", false);

        if (aimingAt != null)
        {
            aimingAt.GetComponent<Zombie>().ResetAsBeingAimed();
            aimingDirection = facingDirection.normalized;
            aimingAt = null;
        }
    }

    private GameObject FindClosestZombie()
    {
        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Enemies");
        GameObject closestZombie = null;
        float closestDistance = Mathf.Infinity;
        foreach (GameObject zombie in zombies)
        {
            float distance = Vector2.Distance(transform.position, zombie.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestZombie = zombie;
            }
        }
        return closestZombie;
    }
}
