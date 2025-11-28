using _Scripts.Player.Controllers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Scripts.UI.Combat
{
    public class Crosshair : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Image crosshairImage;

        [SerializeField]
        private PlayerInputHandler inputHandler;

        [Header("Gamepad Settings")]
        [SerializeField]
        private float gamepadCrosshairDistance = 150f;

        [SerializeField]
        private float smoothSpeed = 15f;

        [Header("Visual")]
        [SerializeField]
        private Color defaultColor = Color.white;

        [SerializeField]
        private Color enemyTargetColor = Color.red;

        [SerializeField]
        private float defaultScale = 1f;

        [SerializeField]
        private float enemyTargetScale = 1.2f;

        private RectTransform rectTransform;
        private Vector2 gamepadCrosshairPosition;
        private Vector2 screenCenter;
        private Vector2 lastMousePosition;
        private bool isUsingMouse;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();

            if (crosshairImage == null)
            {
                crosshairImage = GetComponent<Image>();
            }

            if (inputHandler == null)
            {
                inputHandler = FindFirstObjectByType<PlayerInputHandler>();
            }

            screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        }

        private void Start()
        {
            SetColor(defaultColor);
            SetScale(defaultScale);
            
            gamepadCrosshairPosition = Vector2.zero;
            
            if (Mouse.current != null)
            {
                lastMousePosition = Mouse.current.position.ReadValue();
            }
        }

        private void Update()
        {
            UpdateCrosshairPosition();
        }

        private void UpdateCrosshairPosition()
        {
            if (inputHandler == null) return;
            
            DetectInputType();

            if (isUsingMouse)
            {
                UpdateMousePosition();
            }
            else
            {
                UpdateGamepadPosition();
            }
        }

        private void DetectInputType()
        {
            if (Mouse.current != null)
            {
                Vector2 currentMousePos = Mouse.current.position.ReadValue();
                
                if (Vector2.Distance(currentMousePos, lastMousePosition) > 1f)
                {
                    isUsingMouse = true;
                    lastMousePosition = currentMousePos;
                }
            }
            
            PlayerInputData inputData = inputHandler.InputData;
            if (inputData.aimDirection.sqrMagnitude > 0.1f)
            {
                isUsingMouse = false;
            }
        }

        private void UpdateMousePosition()
        {
            if (Mouse.current != null)
            {
                rectTransform.position = Mouse.current.position.ReadValue();
            }
        }

        private void UpdateGamepadPosition()
        {
            if (inputHandler == null) return;

            PlayerInputData inputData = inputHandler.InputData;
            Vector3 aimDir = inputData.aimDirection;
            
            if (aimDir.sqrMagnitude > 0.1f)
            {
                Vector2 aimDir2D = new Vector2(aimDir.x, aimDir.z).normalized;
                
                Vector2 targetPosition = aimDir2D * gamepadCrosshairDistance;
                
                gamepadCrosshairPosition = Vector2.Lerp(
                    gamepadCrosshairPosition, 
                    targetPosition, 
                    Time.deltaTime * smoothSpeed
                );
            }
            
            rectTransform.position = screenCenter + gamepadCrosshairPosition;
        }
        
        public void SetColor(Color color)
        {
            if (crosshairImage != null)
            {
                crosshairImage.color = color;
            }
        }

        public void SetScale(float scale)
        {
            rectTransform.localScale = Vector3.one * scale;
        }

        public void SetTargetingEnemy(bool targeting)
        {
            if (targeting)
            {
                SetColor(enemyTargetColor);
                SetScale(enemyTargetScale);
            }
            else
            {
                SetColor(defaultColor);
                SetScale(defaultScale);
            }
        }

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }
    }
}