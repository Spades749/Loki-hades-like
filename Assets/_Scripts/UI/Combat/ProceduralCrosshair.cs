using _Scripts.Player.Controllers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Scripts.UI.Combat
{
    public class ProceduralCrosshair : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("PlayerInputHandler pour recuperer les inputs")]
        private PlayerInputHandler inputHandler;

        [Header("Crosshair Settings")]
        [SerializeField]
        [Tooltip("Taille du crosshair")]
        private float crosshairSize = 20f;

        [SerializeField]
        [Tooltip("Epaisseur des lignes")]
        private float lineThickness = 2f;

        [SerializeField]
        [Tooltip("Espace au centre")]
        private float centerGap = 5f;

        [SerializeField]
        [Tooltip("Couleur du crosshair")]
        private Color crosshairColor = Color.green;

        [Header("Gamepad Settings")]
        [SerializeField]
        [Tooltip("Distance du viseur par rapport au centre (pour manette)")]
        private float gamepadCrosshairDistance = 150f;

        [SerializeField]
        [Tooltip("Vitesse de deplacement du viseur (pour manette)")]
        private float smoothSpeed = 15f;

        private RectTransform rectTransform;
        private Image[] crosshairLines;
        private Vector2 gamepadCrosshairPosition;
        private Vector2 screenCenter;
        private Vector2 lastMousePosition;
        private bool isUsingMouse;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();

            if (inputHandler == null)
            {
                inputHandler = FindFirstObjectByType<PlayerInputHandler>();
            }

            screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

            CreateCrosshair();
        }

        private void Start()
        {
            gamepadCrosshairPosition = Vector2.zero;
            
            if (Mouse.current != null)
            {
                lastMousePosition = Mouse.current.position.ReadValue();
            }
        }

        private void CreateCrosshair()
        {
            crosshairLines = new Image[4];
            
            crosshairLines[0] = CreateLine("TopLine", 
                new Vector2(0, centerGap + crosshairSize / 2f), 
                new Vector2(lineThickness, crosshairSize));
            
            crosshairLines[1] = CreateLine("BottomLine", 
                new Vector2(0, -(centerGap + crosshairSize / 2f)), 
                new Vector2(lineThickness, crosshairSize));
            
            crosshairLines[2] = CreateLine("LeftLine", 
                new Vector2(-(centerGap + crosshairSize / 2f), 0), 
                new Vector2(crosshairSize, lineThickness));
            
            crosshairLines[3] = CreateLine("RightLine", 
                new Vector2(centerGap + crosshairSize / 2f, 0), 
                new Vector2(crosshairSize, lineThickness));
            
            SetColor(crosshairColor);
        }

        private Image CreateLine(string name, Vector2 position, Vector2 size)
        {
            GameObject lineObj = new GameObject(name);
            lineObj.transform.SetParent(transform, false);

            RectTransform lineRect = lineObj.AddComponent<RectTransform>();
            lineRect.anchorMin = new Vector2(0.5f, 0.5f);
            lineRect.anchorMax = new Vector2(0.5f, 0.5f);
            lineRect.pivot = new Vector2(0.5f, 0.5f);
            lineRect.anchoredPosition = position;
            lineRect.sizeDelta = size;

            Image lineImage = lineObj.AddComponent<Image>();
            lineImage.color = crosshairColor;

            return lineImage;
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
            crosshairColor = color;
            
            if (crosshairLines != null)
            {
                foreach (Image line in crosshairLines)
                {
                    if (line != null)
                    {
                        line.color = color;
                    }
                }
            }
        }

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }
    }
}