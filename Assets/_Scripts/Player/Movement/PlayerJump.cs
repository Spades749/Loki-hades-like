using UnityEngine;
using Loki.Player.Controllers;
using Loki.Audio.SFX;

namespace Loki.Player.Movement
{
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerJump : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Reference au PlayerMovement")]
        private PlayerMovement playerMovement;

        [SerializeField]
        [Tooltip("Reference au PlayerInputHandler")]
        private PlayerInputHandler inputHandler;

        [Header("Jump Settings")]
        [SerializeField]
        [Tooltip("Force du saut")]
        private float jumpForce = 8f;

        [SerializeField]
        [Tooltip("Nombre de sauts consecutifs autorises (1 = pas de double saut)")]
        private int maxJumpCount = 1;

        [SerializeField]
        [Tooltip("Delai apres atterrissage avant de pouvoir sauter (coyote time)")]
        private float coyoteTime = 0.1f;

        [SerializeField]
        [Tooltip("Temps pendant lequel on peut sauter avant de toucher le sol (jump buffer)")]
        private float jumpBufferTime = 0.1f;

        [Header("Audio")]
        [SerializeField]
        [Tooltip("Son du saut")]
        private AudioClip jumpSound;

        private int currentJumpCount;
        private float lastGroundedTime;
        private float lastJumpPressTime;

        public bool CanJump => currentJumpCount < maxJumpCount;
        public int CurrentJumpCount => currentJumpCount;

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
            UpdateTimers();
            HandleJumpInput();
            ResetJumpCountOnGround();
        }

        private void UpdateTimers()
        {
            if (playerMovement.IsGrounded)
            {
                lastGroundedTime = Time.time;
            }
        }

        private void HandleJumpInput()
        {
            PlayerInputData inputData = inputHandler.InputData;

            if (inputData.jumpPressed)
            {
                lastJumpPressTime = Time.time;
            }

            bool withinCoyoteTime = Time.time - lastGroundedTime <= coyoteTime;
            bool withinJumpBuffer = Time.time - lastJumpPressTime <= jumpBufferTime;
            
            if (withinJumpBuffer && (withinCoyoteTime || CanJump))
            {
                PerformJump();
                lastJumpPressTime = 0f;
            }
        }
        
        private void PerformJump()
        {
            playerMovement.SetVerticalVelocity(jumpForce);

            currentJumpCount++;

            Debug.Log($"Saut effectue ({currentJumpCount}/{maxJumpCount})");

            PlayJumpSound();
        }
        
        private void ResetJumpCountOnGround()
        {
            if (playerMovement.IsGrounded && currentJumpCount > 0)
            {
                currentJumpCount = 0;
            }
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