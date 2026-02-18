using UnityEngine;
using VibeDemo.Weapon;

namespace VibeDemo.Player
{
    /// <summary>
    /// 自动射击系统 - 自动锁定并攻击范围内最近的敌人
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    public class AutoShoot : MonoBehaviour
    {
        [Header("射击设置")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private LayerMask enemyLayer;

        [Header("视觉反馈")]
        [SerializeField] private bool showAttackRange = true;
        [SerializeField] private Color rangeColor = new Color(1f, 0f, 0f, 0.2f);

        private PlayerStats stats;
        private float nextFireTime;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();

            // 如果没有设置发射点，使用玩家自身位置
            if (firePoint == null)
            {
                firePoint = transform;
            }
        }

        private void Update()
        {
            // 检查是否可以射击
            if (Time.time >= nextFireTime)
            {
                TryShoot();
            }
        }

        /// <summary>
        /// 尝试射击最近的敌人
        /// </summary>
        private void TryShoot()
        {
            // 查找范围内最近的敌人
            GameObject target = FindClosestEnemy();

            if (target != null)
            {
                Shoot(target);
                // 设置下次射击时间
                nextFireTime = Time.time + (1f / stats.AttackSpeed);
            }
        }

        /// <summary>
        /// 查找攻击范围内最近的敌人
        /// </summary>
        private GameObject FindClosestEnemy()
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(
                transform.position,
                stats.AttackRange,
                enemyLayer
            );

            if (enemies.Length == 0)
                return null;

            GameObject closest = null;
            float closestDistance = float.MaxValue;

            foreach (var enemy in enemies)
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = enemy.gameObject;
                }
            }

            return closest;
        }

        /// <summary>
        /// 向目标射击
        /// </summary>
        private void Shoot(GameObject target)
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning("未设置弹道预制体！");
                return;
            }

            // 生成弹道
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

            // 设置弹道目标方向
            Vector2 direction = (target.transform.position - firePoint.position).normalized;

            // 获取弹道脚本并初始化
            var aura = projectile.GetComponent<SwordAura>();
            if (aura != null)
            {
                aura.Initialize(direction, stats.AttackDamage);
            }
        }

        /// <summary>
        /// 在编辑器中显示攻击范围
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            if (showAttackRange && stats != null)
            {
                Gizmos.color = rangeColor;
                Gizmos.DrawWireSphere(transform.position, stats.AttackRange);
            }
        }
    }
}
