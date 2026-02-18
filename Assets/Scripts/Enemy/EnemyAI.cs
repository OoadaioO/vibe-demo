using UnityEngine;

namespace VibeDemo.Enemy
{
    /// <summary>
    /// 敌人 AI - 简单的追踪玩家行为
    /// </summary>
    [RequireComponent(typeof(EnemyBase))]
    public class EnemyAI : MonoBehaviour
    {
        private Transform player;
        private EnemyBase enemyBase;
        private Rigidbody2D rb;
        
        [Header("AI 设置")]
        [SerializeField] private float rotationSpeed = 5f;
        
        private void Awake()
        {
            enemyBase = GetComponent<EnemyBase>();
            rb = GetComponent<Rigidbody2D>();
            
            // 如果没有 Rigidbody2D，添加一个
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f; // 2D 俯视角不需要重力
                rb.constraints = RigidbodyConstraints2D.FreezeRotation; // 冻结旋转
            }
        }
        
        private void Start()
        {
            // 查找玩家
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                Debug.LogWarning("未找到带有 'Player' 标签的对象！");
            }
        }
        
        private void FixedUpdate()
        {
            if (enemyBase.IsDead || player == null) return;
            
            MoveTowardsPlayer();
        }
        
        /// <summary>
        /// 向玩家移动
        /// </summary>
        private void MoveTowardsPlayer()
        {
            // 计算朝向玩家的方向
            Vector2 direction = (player.position - transform.position).normalized;
            
            // 使用 Rigidbody2D 移动（更好的物理表现）
            rb.velocity = direction * enemyBase.MoveSpeed;
            
            // 旋转面向玩家（可选）
            RotateTowardsPlayer(direction);
        }
        
        /// <summary>
        /// 旋转面向玩家
        /// </summary>
        private void RotateTowardsPlayer(Vector2 direction)
        {
            // 计算角度
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            
            // 平滑旋转
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle - 90f); // -90 是因为 sprite 默认朝上
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
        
        /// <summary>
        /// 碰撞检测 - 对玩家造成伤害
        /// </summary>
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                // TODO: 对玩家造成伤害
                // PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                // if (playerHealth != null)
                // {
                //     playerHealth.TakeDamage(enemyBase.ContactDamage);
                // }
            }
        }
        
        private void OnCollisionStay2D(Collision2D collision)
        {
            // 持续接触也造成伤害（可选，需要添加冷却时间）
            if (collision.gameObject.CompareTag("Player"))
            {
                // TODO: 添加伤害冷却时间
            }
        }
    }
}
