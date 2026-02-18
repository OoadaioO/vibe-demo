using UnityEngine;

namespace VibeDemo.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerStats))]
    public class PlayerController : MonoBehaviour
    {
        private Rigidbody2D rb;
        private PlayerStats stats;
        private Vector2 moveInput;

        [Header("边界限制")]
        [SerializeField] private bool useBoundary = false;
        [SerializeField] private float boundaryX = 10f;
        [SerializeField] private float boundaryY = 10f;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            stats = GetComponent<PlayerStats>();
        }

        private void FixedUpdate()
        {
            // 使用velocity实现平滑移动
            rb.velocity = moveInput * stats.MoveSpeed;

            // 应用边界限制（如果启用）
            if (useBoundary)
            {
                Vector3 pos = transform.position;
                pos.x = Mathf.Clamp(pos.x, -boundaryX, boundaryX);
                pos.y = Mathf.Clamp(pos.y, -boundaryY, boundaryY);
                transform.position = pos;
            }
        }

        public void SetMoveInput(Vector2 input)
        {
            moveInput = input;
        }
    }
}
