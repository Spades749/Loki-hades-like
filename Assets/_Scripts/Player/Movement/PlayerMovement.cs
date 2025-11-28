using _Scripts.Player.Controllers;
using UnityEngine;

namespace _Scripts.Player.Movement
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField]
        [Tooltip("Reference a l'Animator du joueur")]
        private Animator playerAnimator; 
        
        [Header("References")]
        [SerializeField]
        [Tooltip("Reference au PlayerInputHandler")]
        private PlayerInputHandler inputHandler;

        [Header("Movement Settings")]
        [SerializeField]
        [Tooltip("Vitesse de deplacement du joueur")]
        private float moveSpeed = 5f;

        [SerializeField]
        [Tooltip("Vitesse de rotation du joueur vers la direction de visee")]
        private float rotationSpeed = 720f;

        [Header("Gravity")]
        [SerializeField]
        [Tooltip("Force de gravite appliquee")]
        private float gravity = -20f;

        [SerializeField]
        [Tooltip("Vitesse verticale minimale")]
        private float maxFallSpeed = -40f;

        [Header("Debug")]
        [SerializeField]
        [Tooltip("Active les logs de debug")]
        private bool debugGroundCheck = false;

        private CharacterController characterController;
        private Vector3 velocity;
        
        public bool IsGrounded => characterController != null && characterController.isGrounded;
        public bool IsMoving => velocity.magnitude > 0.1f;
        public Vector3 Velocity => velocity;
        public float MoveSpeed => moveSpeed;
        
        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (inputHandler == null)
            {
                inputHandler = GetComponent<PlayerInputHandler>();
            }

            if (characterController == null)
            {
                Debug.LogError("CharacterController manquant sur le Player");
            }

            if (inputHandler == null)
            {
                Debug.LogError("PlayerInputHandler manquant sur le Player");
            }

            if (playerAnimator == null)
            {
                playerAnimator = GetComponentInChildren<Animator>();
                if (playerAnimator == null)
                {
                    Debug.LogWarning("Animator non trouve sur le Player ou ses enfants");
                }
            }
        }

        private void Update()
        {
            HandleMovement();
            HandleRotation();
            ApplyGravity();
            
            UpdateAnimator();
        }
        
        private void HandleMovement()
        {
            if (inputHandler == null) return;

            PlayerInputData inputData = inputHandler.InputData;
            
            Vector3 moveDirection = new Vector3(inputData.moveInput.x, 0f, inputData.moveInput.y);
            moveDirection.Normalize();
            
            Vector3 horizontalVelocity = moveDirection * moveSpeed;
            velocity.x = horizontalVelocity.x;
            velocity.z = horizontalVelocity.z;
            
            Vector3 finalMove = velocity;
            characterController.Move(finalMove * Time.deltaTime);
        }
        
        private void HandleRotation()
        {
            if (inputHandler == null) return;

            PlayerInputData inputData = inputHandler.InputData;
            
            if (inputData.aimDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(inputData.aimDirection);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }
        
        private void ApplyGravity()
        {
            if (IsGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }
            else
            {
                velocity.y += gravity * Time.deltaTime;
                velocity.y = Mathf.Max(velocity.y, maxFallSpeed);
            }
        }
        
        private void UpdateAnimator()
        {
            if (playerAnimator == null) return;
            
            Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
            float speed = horizontalVelocity.magnitude;
            
            playerAnimator.SetFloat("speed", speed);
            
            if (debugGroundCheck && speed > 0.1f)
            {
                Debug.Log($"[ANIM] Speed: {speed:F2}, Velocity: {velocity}");
            }
        }
        
        public void SetVerticalVelocity(float verticalVelocity)
        {
            velocity.y = verticalVelocity;
        }
        
        public void AddForce(Vector3 force)
        {
            velocity += force;
        }

        public void TeleportTo(Vector3 position)
        {
            characterController.enabled = false;
            transform.position = position;
            velocity = Vector3.zero;
            characterController.enabled = true;

            Debug.Log($"Joueur teleporte a {position}");
        }
        
        public void SetMovementEnabled(bool enabled)
        {
            this.enabled = enabled;
            if (!enabled)
            {
                velocity = Vector3.zero;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying || characterController == null) return;
            
            Vector3 footPosition = transform.position - new Vector3(0, characterController.height / 2f, 0);
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(footPosition, 0.2f);
        }
    }
}