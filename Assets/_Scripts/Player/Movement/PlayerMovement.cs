using UnityEngine;
using Loki.Player.Controllers;

namespace Loki.Player.Movement
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerMovement : MonoBehaviour
    {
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

        [Header("Ground Check")]
        [SerializeField]
        [Tooltip("Offset pour la detection du sol")]
        private float groundCheckDistance = 0.2f;

        [SerializeField]
        [Tooltip("Layer du sol")]
        private LayerMask groundLayer;

        private CharacterController characterController;
        private PlayerInputHandler inputHandler;
        
        private Vector3 velocity;
        private bool isGrounded;
        
        public bool IsGrounded => isGrounded;
        public bool IsMoving => velocity.magnitude > 0.1f;
        public Vector3 Velocity => velocity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            inputHandler = GetComponent<PlayerInputHandler>();
        }

        private void Update()
        {
            CheckGroundStatus();
            HandleMovement();
            HandleRotation();
            ApplyGravity();
        }
        
        private void CheckGroundStatus()
        {
            Vector3 spherePosition = transform.position - new Vector3(0, characterController.height / 2f, 0);
            isGrounded = Physics.CheckSphere(spherePosition, groundCheckDistance, groundLayer);

            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }

        private void HandleMovement()
        {
            PlayerInputData inputData = inputHandler.InputData;

            Vector3 moveDirection = new Vector3(inputData.moveInput.x, 0f, inputData.moveInput.y);
            moveDirection.Normalize();

            Vector3 horizontalVelocity = moveDirection * moveSpeed;
            Vector3 finalVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);

            characterController.Move(finalVelocity * Time.deltaTime);
            
            velocity = finalVelocity;
        }
        
        private void HandleRotation()
        {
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
            if (!isGrounded)
            {
                velocity.y += gravity * Time.deltaTime;
                velocity.y = Mathf.Max(velocity.y, maxFallSpeed);
            }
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
            if (characterController == null) return;
            
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Vector3 spherePosition = transform.position - new Vector3(0, characterController.height / 2f, 0);
            Gizmos.DrawWireSphere(spherePosition, groundCheckDistance);
        }
        
        public void SetVerticalVelocity(float verticalVelocity)
        {
            velocity.y = verticalVelocity;
        }
        
        public void AddForce(Vector3 force)
        {
            velocity += force;
        }
    }
}