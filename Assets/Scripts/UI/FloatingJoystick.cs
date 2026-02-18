using UnityEngine;
using UnityEngine.InputSystem;

namespace VibeDemo.UI
{
    public class FloatingJoystick : MonoBehaviour
    {
        [Header("引用")]
        [SerializeField] private Player.PlayerController playerController;
        [SerializeField] private RectTransform joystickBackground;
        [SerializeField] private RectTransform joystickHandle;

        [Header("设置")]
        [SerializeField] private float joystickRadius = 50f;
        [SerializeField] private float deadZone = 0.1f;

        private InputActions inputActions;
        private Canvas canvas;
        private RectTransform rectTransform;
        private Vector2 joystickCenter;
        private bool isActive;

        private void Awake()
        {
            inputActions = new InputActions();
            canvas = GetComponentInParent<Canvas>();
            rectTransform = GetComponent<RectTransform>();

            // 初始隐藏joystick
            joystickBackground.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (inputActions == null) return;

            inputActions.Player.Enable();
            inputActions.Player.TouchPress.started += OnTouchStarted;
            inputActions.Player.TouchPress.canceled += OnTouchCanceled;
        }

        private void OnDisable()
        {
            if (inputActions == null) return;

            inputActions.Player.TouchPress.started -= OnTouchStarted;
            inputActions.Player.TouchPress.canceled -= OnTouchCanceled;
            inputActions.Player.Disable();
        }

        private void Update()
        {
            if (isActive)
            {
                UpdateJoystick();
            }
        }

        private void OnTouchStarted(InputAction.CallbackContext context)
        {
            Vector2 touchPosition = inputActions.Player.TouchPosition.ReadValue<Vector2>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, touchPosition, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, out Vector2 localPoint);

            joystickCenter = localPoint;
            joystickBackground.anchoredPosition = localPoint;
            joystickBackground.gameObject.SetActive(true);
            isActive = true;
        }

        private void OnTouchCanceled(InputAction.CallbackContext context)
        {
            joystickBackground.gameObject.SetActive(false);
            isActive = false;
            playerController.SetMoveInput(Vector2.zero);
            joystickHandle.anchoredPosition = Vector2.zero;
        }

        private void UpdateJoystick()
        {
            Vector2 touchPosition = inputActions.Player.TouchPosition.ReadValue<Vector2>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, touchPosition, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, out Vector2 localPoint);

            Vector2 offset = localPoint - joystickCenter;
            Vector2 direction = offset.normalized;
            float distance = Mathf.Min(offset.magnitude, joystickRadius);

            joystickHandle.anchoredPosition = direction * distance;

            float normalizedDistance = distance / joystickRadius;

            if (normalizedDistance < deadZone)
            {
                playerController.SetMoveInput(Vector2.zero);
            }
            else
            {
                float adjustedDistance = (normalizedDistance - deadZone) / (1f - deadZone);
                playerController.SetMoveInput(direction * adjustedDistance);
            }
        }
    }
}
