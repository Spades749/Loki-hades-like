using _Scripts.Player.Controllers;
using UnityEngine;

namespace _Scripts.Camera
{
    public class CameraFollowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Transform du joueur a suivre")]
        private Transform playerTarget;

        [SerializeField]
        [Tooltip("Camera Cinemachine (optionnel, pour debug)")]
        private UnityEngine.Camera cinemachineCamera;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("ScriptableObject des settings de camera")]
        private CameraSettings cameraSettings;

        [Header("Offset Settings")]
        [SerializeField]
        [Tooltip("Distance maximale de l'offset depuis le joueur")]
        private float maxOffsetDistance = 3f;

        [SerializeField]
        [Tooltip("Vitesse de lissage de l'offset")]
        private float offsetSmoothSpeed = 5f;

        [SerializeField]
        [Tooltip("Influence du curseur sur l'offset (0 = aucune, 1 = totale)")]
        [Range(0f, 1f)]
        private float cursorInfluence = 0.5f;

        private PlayerInputHandler inputHandler;
        private Vector3 currentOffset;
        private Vector3 targetOffset;

        private void Awake()
        {
            ValidateReferences();
        }

        private void Start()
        {
            if (playerTarget != null && inputHandler == null)
            {
                inputHandler = playerTarget.GetComponent<PlayerInputHandler>();
                
                if (inputHandler == null)
                {
                    Debug.LogWarning("PlayerInputHandler non trouve sur le Player");
                }
            }
        }

        private void LateUpdate()
        {
            if (playerTarget == null) return;

            UpdateTargetOffset();
            SmoothOffset();
            UpdatePosition();
        }
        
        private void UpdateTargetOffset()
        {
            if (inputHandler == null) return;
            
            Vector3 aimDirection = inputHandler.InputData.aimDirection;
            
            targetOffset = aimDirection * maxOffsetDistance * cursorInfluence;
            targetOffset.y = 0f;
        }
        
        private void SmoothOffset()
        {
            currentOffset = Vector3.Lerp(
                currentOffset,
                targetOffset,
                Time.deltaTime * offsetSmoothSpeed
            );
        }
        
        private void UpdatePosition()
        {
            if (playerTarget == null) return;
            
            transform.position = playerTarget.position + currentOffset;
        }
        
        private void ValidateReferences()
        {
            if (playerTarget == null)
            {
                Debug.LogError("PlayerTransform non assigne dans CameraFollowController");
            }

            if (cameraSettings == null)
            {
                Debug.LogWarning("CameraSettings non assigne dans CameraFollowController");
            }
        }

        public void SetTarget(Transform target)
        {
            playerTarget = target;
            
            if (target != null)
            {
                inputHandler = target.GetComponent<PlayerInputHandler>();
            }
        }
        
        public void ResetOffset()
        {
            currentOffset = Vector3.zero;
            targetOffset = Vector3.zero;
        }

        private void OnDrawGizmosSelected()
        {
            if (playerTarget == null) return;
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(playerTarget.position, 0.5f);
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(playerTarget.position, transform.position);
            Gizmos.DrawWireSphere(transform.position, 0.3f);
            
            Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
            Gizmos.DrawWireSphere(playerTarget.position, maxOffsetDistance);
        }
    }
}