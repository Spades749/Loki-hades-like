using _Scripts.Player.Controllers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Scripts.UI.Combat
{
    /// <summary>
    /// Viseur dynamique compatible New Input System qui suit la souris ou le stick droit.
    /// </summary>
    public class Crosshair : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Image du viseur")]
        private Image crosshairImage;

        [SerializeField]
        [Tooltip("PlayerInputHandler pour recuperer les inputs")]
        private PlayerInputHandler inputHandler;

        [Header("Gamepad Settings")]
        [SerializeField]
        [Tooltip("Distance du viseur par rapport au centre (pour manette)")]
        private float gamepadCrosshairDistance = 150f;

        [SerializeField]
        [Tooltip("Vitesse de deplacement du viseur (pour manette)")]
        private float smoothSpeed = 15f;

        [Header("Visual")]
        [SerializeField]
        [Tooltip("Couleur par defaut")]
        private Color defaultColor = Color.white;

        [SerializeField]
        [Tooltip("Couleur quand on vise un ennemi")]
        private Color enemyTargetColor = Color.red;

        [SerializeField]
        [Tooltip("Echelle par defaut")]
        private float defaultScale = 1f;

        [SerializeField]
        [Tooltip("Echelle quand on vise un ennemi")]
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

            // Detection de l'input actif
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
            // Verifie si la souris a bouge
            if (Mouse.current != null)
            {
                Vector2 currentMousePos = Mouse.current.position.ReadValue();
                
                if (Vector2.Distance(currentMousePos, lastMousePosition) > 1f)
                {
                    isUsingMouse = true;
                    lastMousePosition = currentMousePos;
                }
            }

            // Verifie si le stick droit est utilise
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
                // Convertir la direction 3D en 2D (x, z) -> (x, y)
                Vector2 aimDir2D = new Vector2(aimDir.x, aimDir.z).normalized;
                
                // Position cible basee sur la direction
                Vector2 targetPosition = aimDir2D * gamepadCrosshairDistance;

                // Smooth vers la cible
                gamepadCrosshairPosition = Vector2.Lerp(
                    gamepadCrosshairPosition, 
                    targetPosition, 
                    Time.deltaTime * smoothSpeed
                );
            }

            // Applique la position relative au centre de l'ecran
            rectTransform.position = screenCenter + gamepadCrosshairPosition;
        }

        /// <summary>
        /// Change la couleur du viseur
        /// </summary>
        public void SetColor(Color color)
        {
            if (crosshairImage != null)
            {
                crosshairImage.color = color;
            }
        }

        /// <summary>
        /// Change l'echelle du viseur
        /// </summary>
        public void SetScale(float scale)
        {
            rectTransform.localScale = Vector3.one * scale;
        }

        /// <summary>
        /// Active le mode "vise un ennemi"
        /// </summary>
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

        /// <summary>
        /// Active/desactive le viseur
        /// </summary>
        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }
    }
}