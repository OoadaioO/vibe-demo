using UnityEngine;

namespace VibeDemo.Camera
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("跟随目标")]
        [SerializeField] private Transform target;

        [Header("跟随设置")]
        [SerializeField] private Vector3 offset = new Vector3(0, 0, -10f);
        [SerializeField] private bool useSmoothing = false;
        [SerializeField] private float smoothTime = 0.1f;

        [Header("边界限制（可选）")]
        [SerializeField] private bool useBounds = false;
        [SerializeField] private float minX = -10f;
        [SerializeField] private float maxX = 10f;
        [SerializeField] private float minY = -10f;
        [SerializeField] private float maxY = 10f;

        private Vector3 velocity = Vector3.zero;

        private void LateUpdate()
        {
            if (target == null)
                return;

            // 计算目标位置
            Vector3 targetPosition = target.position + offset;

            Vector3 newPosition;

            if (useSmoothing)
            {
                // 使用SmoothDamp实现平滑跟随
                newPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
            }
            else
            {
                // 直接跟随，无延迟
                newPosition = targetPosition;
            }

            // 应用边界限制
            if (useBounds)
            {
                newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
                newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);
            }

            transform.position = newPosition;
        }
    }
}
