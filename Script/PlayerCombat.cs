using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Animator animator;
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;

    private PlayerMovement playerMovement;
    private Vector3 attackPointStartPos;
    public int attackDamage = 1;

    public float attacRate = 1f;
    public AudioClip playerAttackSFX;
    float nextAttackTime = 0f;

    AudioSource SFX;
    
    

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        attackPointStartPos = attackPoint.localPosition; // simpan posisi awal
        SFX = GetComponent<AudioSource>();
        
    }

    void Update()
    {
        UpdateAttackPointDirection();

        if(Time.time >= nextAttackTime)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Attack(); 
                nextAttackTime = Time.time + 1f / attacRate;
            }
        }
    }

    void UpdateAttackPointDirection()
    {
        if (playerMovement.facingRight)
        {
            attackPoint.localPosition = new Vector3(
                Mathf.Abs(attackPointStartPos.x),
                attackPointStartPos.y,
                attackPointStartPos.z
            );
        }
        else
        {
            attackPoint.localPosition = new Vector3(
                -Mathf.Abs(attackPointStartPos.x),
                attackPointStartPos.y,
                attackPointStartPos.z
            );
        }
    }

    void Attack()
    {
        animator.SetTrigger("Attack");
        SFX.PlayOneShot(playerAttackSFX);

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("we attack the enemy");
            enemy.GetComponent<Enemy>().TakeDamage(attackDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
