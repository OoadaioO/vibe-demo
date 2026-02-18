using UnityEngine;

namespace VibeDemo.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("移动属性")]
        [SerializeField] private float moveSpeed = 5f;

        [Header("攻击属性")]
        [SerializeField] private float attackRange = 5f;
        [SerializeField] private float attackDamage = 20f;
        [SerializeField] private float attackSpeed = 1f; // 每秒攻击次数

        public float MoveSpeed => moveSpeed;
        public float AttackRange => attackRange;
        public float AttackDamage => attackDamage;
        public float AttackSpeed => attackSpeed;

        // 为未来扩展预留接口
        // public float MaxHealth { get; set; }
        // public float CurrentHealth { get; set; }
    }
}
