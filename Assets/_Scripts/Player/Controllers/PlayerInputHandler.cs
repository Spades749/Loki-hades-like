using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts.Player.Controllers
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerInputHandler : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField]
        [Tooltip("Camera principale pour les calculs de visee")]
        private UnityEngine.Camera mainCamera;

        [Header("Aim Settings")]
        [SerializeField]
        [Tooltip("Sensibilite de la visee pour la souris")]
        private float mouseSensitivity = 1f;

        [SerializeField]
        [Tooltip("Sensibilite de la visee pour le stick droit")]
        private float stickSensitivity = 300f;

        [SerializeField]
        [Tooltip("Distance de visee depuis le joueur")]
        private float aimDistance = 10f;

        [Header("Input State")]
        [SerializeField]
        [Tooltip("Donnees d'input actuelles (debug)")]
        private PlayerInputData currentInputData;

        private PlayerInput playerInput;
        private bool isUsingGamepad;
        
        public PlayerInputData InputData => currentInputData;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();

            if (mainCamera == null)
            {
                mainCamera = UnityEngine.Camera.main;
                
                if (mainCamera == null)
                {
                    mainCamera = FindFirstObjectByType<UnityEngine.Camera>();
                }
                
                if (mainCamera == null)
                {
                    Debug.LogError("Aucune camera trouvee dans la scene");
                }
            }

            if (mainCamera == null)
            {
                Debug.LogError("Aucune camera trouvee pour le PlayerInputHandler");
            }
        }

        private void Update()
        {
            UpdateAimWorldPosition();
            UpdateAimDirection();
        }

        private void LateUpdate()
        {
            currentInputData.ResetOneTimeInputs();
        }

        #region Input System Callbacks
        
        public void OnMove(InputAction.CallbackContext context)
        {
            currentInputData.moveInput = context.ReadValue<Vector2>();
        }
        
        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                currentInputData.jumpPressed = true;
            }

            currentInputData.jumpHeld = context.ReadValueAsButton();
        }
        
        public void OnNormalAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                currentInputData.normalAttackPressed = true;
            }
        }
        
        public void OnSpecialAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                currentInputData.specialAttackPressed = true;
            }
        }
        
        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                currentInputData.interactPressed = true;
            }
        }
        
        public void OnAim(InputAction.CallbackContext context)
        {
            Vector2 rawAimInput = context.ReadValue<Vector2>();
            
            isUsingGamepad = context.control.device is Gamepad;
            
            if (isUsingGamepad)
            {
                currentInputData.aimInput = rawAimInput * stickSensitivity * Time.deltaTime;
            }
            else
            {
                currentInputData.aimInput = rawAimInput * mouseSensitivity;
            }
        }
        
        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                currentInputData.pausePressed = true;
            }
        }

        #endregion

        #region Aim Calculations
        
        private void UpdateAimWorldPosition()
        {
            if (mainCamera == null) return;

            if (isUsingGamepad)
            {
                Vector3 playerPosition = transform.position;
                Vector3 offset = new Vector3(currentInputData.aimInput.x, 0f, currentInputData.aimInput.y).normalized * aimDistance;
                currentInputData.aimWorldPosition = playerPosition + offset;
            }
            else
            {
                Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
                Plane groundPlane = new Plane(Vector3.up, transform.position);

                if (groundPlane.Raycast(ray, out float distance))
                {
                    currentInputData.aimWorldPosition = ray.GetPoint(distance);
                }
            }
        }
        
        private void UpdateAimDirection()
        {
            Vector3 directionToAim = currentInputData.aimWorldPosition - transform.position;
            directionToAim.y = 0f;
            currentInputData.aimDirection = directionToAim.normalized;
        }

        #endregion

        #region Input State Queries
        
        public void SetInputEnabled(bool enabled)
        {
            if (enabled)
            {
                playerInput.ActivateInput();
            }
            else
            {
                playerInput.DeactivateInput();
            }
        }
        
        public void SwitchControlScheme(string schemeName)
        {
            playerInput.SwitchCurrentControlScheme(schemeName);
        }

        #endregion

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;
            
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, currentInputData.aimDirection * 3f);
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(currentInputData.aimWorldPosition, 0.2f);
        }
    }
}