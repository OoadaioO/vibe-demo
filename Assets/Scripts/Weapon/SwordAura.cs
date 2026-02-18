using UnityEngine;
using VibeDemo.Enemy;

namespace VibeDemo.Weapon
{
    /// <summary>
    /// 剑气弹道 - 直线飞行并对敌人造成伤害
    /// </summary>
    public class SwordAura : MonoBehaviour
    {
        [Header("弹道属性")]
        [SerializeField] private float speed = 10f;
        [SerializeField] private float lifetime = 3f;

        private Vector2 direction;
        private float damage;
        private bool isInitialized = false;
        private Rigidbody2D rb;

        /// <summary>
        /// 初始化弹道
        /// </summary>
        public void Initialize(Vector2 dir, float dmg)
        {
            rb = GetComponent<Rigidbody2D>();
            direction = dir.normalized;
            damage = dmg;
            isInitialized = true;

            // 设置旋转角度，使剑气朝向飞行方向
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            // 设置速度
            if (rb != null)
            {
                rb.velocity = direction * speed;
            }

            // 设置生命周期
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            // 不再需要在 Update 中移动，由 Rigidbody2D 的 velocity 处理
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // 检查是否碰到敌人
            var enemy = other.GetComponent<EnemyBase>();
            if (enemy != null && !enemy.IsDead)
            {
                // 对敌人造成伤害
                enemy.TakeDamage(damage);

                // 销毁弹道
                Destroy(gameObject);
            }
        }
    }
}
