using UnityEngine;
using UnityEngine.SceneManagement;

public class Zombie : MonoBehaviour
{
    public float speed = 2f;
    public int scoreValue = 1;
    public GameObject target;
    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        isDead = false;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isDead)
        {
            StopMoving();
            StopColliding();
            return;
        }

        if (player != null && FinishedSpawnAnimation())
        {
            WalkTowardsPlayer();
        }
    }

    private void StopMoving()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void StopColliding()
    {
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }
    }

    private bool FinishedSpawnAnimation()
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName("ZombieWalk");
    }

    private void WalkTowardsPlayer() 
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;

        // Flip
        if (direction.x != 0)
        {
            transform.localScale = new Vector3(-Mathf.Sign(direction.x), 1, 1);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision != null)
        {
            if (HasHittedBullet(collision))
            {
                AddScoreToPlayer();
                animator.SetBool("IsDead", true);
                GetComponent<AudioSource>().Play();
                isDead = true;
            }
            else if (HasHittedPlayer(collision)) {
                SceneManager.LoadScene("GameOver");
            }    
        }
    }

    private bool HasHittedBullet(Collision2D collision)
    {
        return collision.gameObject.CompareTag("Bullet");
    }

    private bool HasHittedPlayer(Collision2D collision)
    {
        return collision.gameObject.CompareTag("Player");
    }

    private void AddScoreToPlayer()
    {
        if (player != null)
        {
            Player playerScript = player.GetComponent<Player>();
            if (playerScript != null)
            {
                playerScript.AddScore(scoreValue);
            }
        }
    }

    public void SetAsBeingAimed()
    {
        target.SetActive(true);
    }
    public void ResetAsBeingAimed()
    {
        target.SetActive(false);
    }
}
