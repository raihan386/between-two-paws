using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float detectionRange = 5f;
    private float distance;
    NavMeshAgent navMeshAgent;
    public int maxHealth = 3;
    public Animator animator;
    public AudioClip enemyHurtSFX;
    public AudioClip enemyDieSFX;
    int currentHealth;
    bool IsDead = false;
    AudioSource SFX;
    Vector2 movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        navMeshAgent =GetComponent<NavMeshAgent>();
        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        SFX = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsDead)
        {
            movement = Vector2.zero;
            return;
        }

        if (target == null) return; // aman dari null reference
        navMeshAgent.SetDestination(target.position);

        float distance = Vector2.Distance(target.position, transform.position); // Hitung jarak antara enemy dan target (player)
        Vector2 direction = (target.transform.position - transform.position).normalized; // Hitung arah dari enemy ke player (normalized = panjang vector = 1)

        if (distance < detectionRange) // Jika jarak lebih kecil dari chase range (player dalam jangkauan)
        {
            movement = direction;
            navMeshAgent.SetDestination (target.position);
            animator.SetFloat("Horizontal",Mathf.Abs(movement.x));
            animator.SetFloat("Vertical", Mathf.Abs(movement.y));
            animator.SetFloat("Speed", movement.magnitude);
            FlipTowardsTarget();
        }
        else
        {
            navMeshAgent.ResetPath();
            movement = Vector2.zero;
            animator.SetFloat("Horizontal", 0f); // Set horizontal = 0 (tidak bergerak)
            animator.SetFloat("Vertical", 0f); // Set vertical = 0 (tidak bergerak)
            animator.SetFloat("Speed", 0f); // Set speed = 0 (animasi diam)
        }
    }

    public void TakeDamage (int damage)
    {
        currentHealth -= damage;
        animator.SetTrigger("Hurt");
        SFX.PlayOneShot(enemyHurtSFX);

        if(currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Enemy Die");
        animator.SetBool("IsDead", true);
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Destroy(gameObject, 2f);
        navMeshAgent.enabled = false; // stop movement
        IsDead = true;
        if (IsDead) return; 
        SFX.PlayOneShot(enemyDieSFX);
    }

    void FlipTowardsTarget()
{
    if (movement.x < 0)
    {
        transform.localScale = new Vector3(-1, 1, 1); // hadap kiri
    }
    else if (movement.x > 0)
    {
        transform.localScale = new Vector3(1, 1, 1); // hadap kanan
    }
}
}
