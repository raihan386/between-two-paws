using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    Vector2 movement;
    public Animator animator;

    public bool facingRight = true; // ⬅️ arah hadap

    public KeyManager keyManager;
    public int maxHealth = 4;
    public int currentHealth;
    public HealthBar healthBar;
    public MainMenu gameManager;
    public AudioClip getKeySFX;
    public AudioClip getHealthSFX;
    public AudioClip playerDieSFX;
    public AudioClip playerHurtSFX;

    bool isDead = false;
    AudioSource SFX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
        if (gameManager != null && gameManager.gameOverUI != null)
        {
            gameManager.gameOverUI.SetActive(false);
        }
        SFX = GetComponent<AudioSource>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        animator.SetFloat("Horizontal",Mathf.Abs(movement.x));
        animator.SetFloat("Vertical", movement.y);
        animator.SetFloat("Speed", movement.sqrMagnitude);

        // 🔁 Flip berdasarkan arah horizontal
        if (movement.x > 0 && !facingRight)
            Flip();
        else if (movement.x < 0 && facingRight)
            Flip();


        if(Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(1);
            SFX.PlayOneShot(playerHurtSFX);
        }

        if(isDead)
        {
            movement = Vector2.zero;
            return;
        }
    }

    void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (healthBar != null) healthBar.SetHealth(currentHealth);
        if (animator != null) animator.SetTrigger("Hurt");
        SFX.PlayOneShot(playerHurtSFX);


        if(currentHealth <= 0)
        {
            isDead = true;
            Destroy(gameObject, 0.5f);
            SFX.PlayOneShot(playerDieSFX);
            if (gameManager != null && gameManager.gameOverUI != null)
            {
                gameManager.gameOverUI.SetActive(true);
            }
            if (animator != null) animator.SetBool("isDead", true);
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void Flip()
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Key")
        {
            Destroy(collision.gameObject); 
            keyManager.keyCount++;
            SFX.PlayOneShot(getKeySFX);
            Debug.Log("Player Get Key");
        }

        if(collision.gameObject.layer == LayerMask.NameToLayer("NextKey"))
        {
            SceneManager.LoadScene(14);
        }

        if(collision.gameObject.tag == "Door")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        if(collision.gameObject.tag == "HealthPower")
        {
            if(currentHealth < maxHealth)
            {
                currentHealth += 1;
                healthBar.SetHealth(currentHealth);
            }
            SFX.PlayOneShot(getHealthSFX);
            Destroy(collision.gameObject);
        }
        
        if(collision.gameObject.tag == "Enemy") // Jika bertabrakan dengan GameObject ber-tag "Enemy"
        {
            
            TakeDamage(1); // Kurangi 1 darah

        }

        if(collision.gameObject.tag == "Cutscenehealth")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        
        if(collision.gameObject.tag == "CutsceneNPC")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        if(collision.gameObject.tag == "CutsceneEnemy")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        if(collision.gameObject.tag == "CutsceneRockdoor")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        if(collision.gameObject.tag == "CutsceneSecondEnemy")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        if(collision.gameObject.tag == "CutsceneMeetPiw")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        if(collision.gameObject.tag == "CutsceneBrokenRock")
        {
            SceneManager.LoadScene(14);
        }

    }
}
