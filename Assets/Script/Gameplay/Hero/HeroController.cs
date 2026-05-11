using UnityEngine;

public class HeroController : MonoBehaviour
{
    [Header("Base Stats")]
    public float maxHp = 100f;
    public float currentHp;
    public float baseAttack = 10f;
    public float attackSpeed = 1f; // Attacks per second
    public float critRate = 0.1f; // 10%
    public float critDamage = 1.5f; // 150%
    public float attackRange = 5f;

    [Header("Components")]
    public Animator animator;
    
    private float attackTimer;
    private MonsterController currentTarget;

    private void Start()
    {
        currentHp = maxHp;
        if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
        {
            GameManager.Instance.uiManager.UpdateHeroHealth(currentHp, maxHp);
        }
    }

    private void Update()
    {
        attackTimer -= Time.deltaTime;

        FindTarget();

        if (currentTarget != null && attackTimer <= 0f)
        {
            Attack();
            attackTimer = 1f / attackSpeed;
        }
    }

    private void FindTarget()
    {
        if (currentTarget != null && !currentTarget.IsDead)
            return;

        // Dùng OverlapCircle để tìm quái trong tầm đánh
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, attackRange);
        float closestDistance = Mathf.Infinity;
        MonsterController closestMonster = null;

        foreach (var hit in hitColliders)
        {
            MonsterController monster = hit.GetComponent<MonsterController>();
            if (monster != null && !monster.IsDead)
            {
                float distance = Vector2.Distance(transform.position, monster.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestMonster = monster;
                }
            }
        }

        currentTarget = closestMonster;
    }

    private void Attack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        if (currentTarget != null)
        {
            bool isCrit = Random.value < critRate;
            float damage = baseAttack;
            if (isCrit)
            {
                damage *= critDamage;
            }

            // Có thể mở rộng DamageSystem thay vì gọi trực tiếp
            currentTarget.TakeDamage(damage, isCrit);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHp -= amount;
        if (currentHp < 0) currentHp = 0;

        if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
        {
            GameManager.Instance.uiManager.UpdateHeroHealth(currentHp, maxHp);
        }

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Xử lý khi hero chết
        Debug.Log("Hero Died! Game Over or Restart Stage");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
