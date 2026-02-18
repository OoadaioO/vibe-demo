using UnityEngine;

namespace VibeDemo.Enemy
{
    /// <summary>
    /// 敌人基类 - 管理敌人的基础属性和生命值
    /// </summary>
    public class EnemyBase : MonoBehaviour
    {
        [Header("敌人属性")]
        [SerializeField] private float maxHealth = 50f;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float contactDamage = 10f;
        [SerializeField] private int experienceValue = 10;
        
        [Header("视觉反馈")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color damageFlashColor = Color.red;
        [SerializeField] private float flashDuration = 0.1f;
        
        private float currentHealth;
        private Color originalColor;
        private bool isDead = false;
        
        public float MoveSpeed => moveSpeed;
        public float ContactDamage => contactDamage;
        public bool IsDead => isDead;
        
        protected virtual void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
        }
        
        protected virtual void Start()
        {
            currentHealth = maxHealth;
        }
        
        /// <summary>
        /// 受到伤害
        /// </summary>
        public void TakeDamage(float damage)
        {
            if (isDead) return;
            
            currentHealth -= damage;
            
            // 受击闪烁效果
            if (spriteRenderer != null)
            {
                StartCoroutine(FlashDamage());
            }
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
        /// <summary>
        /// 受击闪烁协程
        /// </summary>
        private System.Collections.IEnumerator FlashDamage()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = damageFlashColor;
                yield return new WaitForSeconds(flashDuration);
                spriteRenderer.color = originalColor;
            }
        }
        
        /// <summary>
        /// 死亡处理
        /// </summary>
        protected virtual void Die()
        {
            if (isDead) return;
            
            isDead = true;
            
            // TODO: 掉落经验值
            // ExperienceManager.Instance?.SpawnExperience(transform.position, experienceValue);
            
            // 销毁敌人
            Destroy(gameObject);
        }
        
        /// <summary>
        /// 设置敌人强度（用于随时间增强）
        /// </summary>
        public void SetDifficulty(float multiplier)
        {
            maxHealth *= multiplier;
            currentHealth = maxHealth;
            contactDamage *= multiplier;
        }
    }
}
