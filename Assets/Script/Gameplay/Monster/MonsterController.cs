using UnityEngine;
using System.Collections;

public class MonsterController : MonoBehaviour
{
    [Header("Stats")]
    public float maxHp = 50f;
    public float currentHp;
    public float moveSpeed = 2f;
    public int goldDrop = 5;
    public float attackDamage = 5f;
    public float attackRange = 1.5f;
    public float attackSpeed = 1f;

    public bool IsDead { get; private set; }

    private float attackTimer;
    private HeroController targetHero;
    private Animator animator;

    private void Start()
    {
        currentHp = maxHp;
        animator = GetComponent<Animator>();
        IsDead = false;

        if (GameManager.Instance != null)
        {
            targetHero = GameManager.Instance.heroController;
        }
    }

    private void Update()
    {
        if (IsDead || targetHero == null) return;

        float distanceToHero = Vector2.Distance(transform.position, targetHero.transform.position);

        if (distanceToHero > attackRange)
        {
            // Move towards hero
            transform.position = Vector2.MoveTowards(transform.position, targetHero.transform.position, moveSpeed * Time.deltaTime);
        }
        else
        {
            // Attack hero
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                Attack();
                attackTimer = 1f / attackSpeed;
            }
        }
    }

    private void Attack()
    {
        if (animator != null) animator.SetTrigger("Attack");
        targetHero.TakeDamage(attackDamage);
    }

    public void TakeDamage(float damage, bool isCrit)
    {
        if (IsDead) return;

        currentHp -= damage;
        
        if (animator != null) animator.SetTrigger("Hit");
        
        // Spawn Floating Text
        if (DamageSystem.Instance != null)
        {
            DamageSystem.Instance.SpawnDamageText(transform.position, damage, isCrit);
        }
        
        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        IsDead = true;
        if (animator != null) animator.SetTrigger("Die");
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(goldDrop);
            if (GameManager.Instance.stageManager != null)
            {
                GameManager.Instance.stageManager.OnMonsterKilled();
            }
        }

        // Hủy object hoặc trả về Pool
        Destroy(gameObject, 1f); 
    }
}
