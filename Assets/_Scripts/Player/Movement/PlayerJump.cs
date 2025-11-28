using _Scripts.Audio.SFXManager;
using _Scripts.Player.Controllers;
using UnityEngine;

namespace _Scripts.Player.Movement
{
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerJump : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private PlayerMovement playerMovement;
        [SerializeField]
        private PlayerInputHandler inputHandler;

        [Header("Jump Settings")]
        [SerializeField]
        private float jumpForce = 8f;

        [SerializeField]
        private int maxJumpCount = 1;

        [SerializeField]
        private float coyoteTime = 0.1f;

        [SerializeField]
        private float jumpBufferTime = 0.1f;

        [Header("Audio")]
        [SerializeField]
        private AudioClip jumpSound;

        [Header("Debug")]
        [SerializeField]
        private bool debugMode = true;

        private int currentJumpCount;
        private float lastGroundedTime = -999f;
        private float lastJumpPressTime = -999f;
        private bool wasGroundedLastFrame = false;

        public bool CanJump => currentJumpCount < maxJumpCount;
        public int CurrentJumpCount => currentJumpCount;
        
        [SerializeField]
        private Animator playerAnimator;

        private void Awake()
        {
            if (playerMovement == null)
            {
                playerMovement = GetComponent<PlayerMovement>();
            }

            if (inputHandler == null)
            {
                inputHandler = GetComponent<PlayerInputHandler>();
            }
        }

        private void Update()
        {
            UpdateGroundedState();
            HandleJumpInput();
        }

        private void UpdateGroundedState()
        {
            bool isGroundedNow = playerMovement.IsGrounded;
            
            if (isGroundedNow)
            {
                lastGroundedTime = Time.time;
                
                if (!wasGroundedLastFrame && currentJumpCount > 0)
                {
                    currentJumpCount = 0;
                    playerAnimator.SetBool("jumpInAir", false);
                }
            }

            wasGroundedLastFrame = isGroundedNow;
        }
        
        private void HandleJumpInput()
        {
            PlayerInputData inputData = inputHandler.InputData;
            
            if (inputData.jumpPressed)
            {
                lastJumpPressTime = Time.time;
                if (debugMode)
                {
                    Debug.Log($"Jump input enregistre (currentJumpCount : {currentJumpCount}/{maxJumpCount}, isGrounded : {playerMovement.IsGrounded})");
                }
            }
            
            float timeSinceGrounded = Time.time - lastGroundedTime;
            float timeSinceJumpPress = Time.time - lastJumpPressTime;

            bool withinCoyoteTime = timeSinceGrounded <= coyoteTime;
            bool withinJumpBuffer = timeSinceJumpPress <= jumpBufferTime;
            bool isGrounded = playerMovement.IsGrounded;
            
            if (withinJumpBuffer)
            {
                bool canJumpFromGround = (isGrounded || withinCoyoteTime) && currentJumpCount == 0;
                bool canDoubleJump = !isGrounded && currentJumpCount > 0 && currentJumpCount < maxJumpCount;

                if (canJumpFromGround || canDoubleJump)
                {
                    PerformJump();
                    lastJumpPressTime = -999f;
                }
                else if (debugMode)
                {
                    Debug.Log($"Saut refuse : isGrounded={isGrounded}, withinCoyote={withinCoyoteTime}, count={currentJumpCount}, timeSinceGrounded={timeSinceGrounded:F2}");
                }
            }
        }

        private void PerformJump()
        {
            playerAnimator.SetTrigger("jump");
            playerAnimator.SetBool("jumpInAir", true);
            playerMovement.SetVerticalVelocity(jumpForce);

            currentJumpCount++;
            PlayJumpSound();
        }
        
        private void PlayJumpSound()
        {
            if (jumpSound != null && SFXManager.Instance != null)
            {
                SFXManager.Instance.PlaySound(jumpSound, transform.position);
            }
        }
        
        public void SetJumpEnabled(bool enabled)
        {
            this.enabled = enabled;
        }
        
        public void ResetJumpCount()
        {
            currentJumpCount = 0;
        }
    }
}