using UnityEngine;
using Unity.Cinemachine;
using Loki.Player.Controllers;

namespace Loki.Camera
{
    public class CameraFollowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Transform du joueur")]
        private Transform playerTransform;

        [SerializeField]
        [Tooltip("Camera Cinemachine V3")]
        private CinemachineCamera cinemachineCamera;

        [SerializeField]
        [Tooltip("Handler d'input du joueur pour la visee")]
        private PlayerInputHandler inputHandler;

        [Header("Offset Settings")]
        [SerializeField]
        [Tooltip("Distance maximale de l'offset par rapport au joueur")]
        private float maxOffsetDistance = 3f;

        [SerializeField]
        [Tooltip("Vitesse de deplacement de l'offset (smoothing)")]
        private float offsetSmoothSpeed = 5f;

        [SerializeField]
        [Tooltip("Multiplicateur de l'influence du curseur (0 = pas d'offset, 1 = offset max)")]
        [Range(0f, 1f)]
        private float cursorInfluence = 0.5f;

        [Header("Camera Bounds")]
        [SerializeField]
        [Tooltip("Limite la camera dans une zone (optionnel)")]
        private bool useBounds = false;

        [SerializeField]
        [Tooltip("Limites de la camera (min et max sur X et Z)")]
        private Bounds cameraBounds = new Bounds(Vector3.zero, new Vector3(50f, 0f, 50f));
        
        private Transform followTarget;
        private Vector3 currentOffset;
        private Vector3 targetOffset;

        private void Awake()
        {
            InitializeFollowTarget();
            ValidateReferences();
        }

        private void Start()
        {
            if (cinemachineCamera != null && followTarget != null)
            {
                cinemachineCamera.Follow = followTarget;
                cinemachineCamera.LookAt = followTarget;
            }
        }
        
        private void InitializeFollowTarget()
        {
            GameObject targetObj = new GameObject("CameraFollowTarget");
            followTarget = targetObj.transform;
            followTarget.SetParent(null);

            if (playerTransform != null)
            {
                followTarget.position = playerTransform.position;
            }
        }
        
        private void ValidateReferences()
        {
            if (playerTransform == null)
            {
                Debug.LogError("PlayerTransform non assigne dans CameraFollowController");
            }

            if (cinemachineCamera == null)
            {
                Debug.LogError("CinemachineCamera non assignee dans CameraFollowController");
            }

            if (inputHandler == null)
            {
                inputHandler = FindFirstObjectByType<PlayerInputHandler>();
                if (inputHandler == null)
                {
                    Debug.LogError("PlayerInputHandler non trouve");
                }
            }
        }

        private void LateUpdate()
        {
            if (playerTransform == null || followTarget == null) return;

            UpdateTargetOffset();
            UpdateFollowTarget();
        }
        
        private void UpdateTargetOffset()
        {
            if (inputHandler == null) return;
            
            Vector3 aimDirection = inputHandler.InputData.aimDirection;
            
            if (aimDirection.sqrMagnitude < 0.01f)
            {
                targetOffset = Vector3.zero;
                return;
            }
            
            targetOffset = aimDirection * maxOffsetDistance * cursorInfluence;
            
            targetOffset.y = 0f;
        }
        
        private void UpdateFollowTarget()
        {
            Vector3 basePosition = playerTransform.position;
            
            currentOffset = Vector3.Lerp(currentOffset, targetOffset, offsetSmoothSpeed * Time.deltaTime);
            
            Vector3 targetPosition = basePosition + currentOffset;
            
            if (useBounds)
            {
                targetPosition = ClampPositionToBounds(targetPosition);
            }
            
            followTarget.position = targetPosition;
        }

        private Vector3 ClampPositionToBounds(Vector3 position)
        {
            Vector3 min = cameraBounds.min;
            Vector3 max = cameraBounds.max;

            position.x = Mathf.Clamp(position.x, min.x, max.x);
            position.z = Mathf.Clamp(position.z, min.z, max.z);

            return position;
        }

        public void SnapToPlayer()
        {
            if (playerTransform != null && followTarget != null)
            {
                currentOffset = Vector3.zero;
                targetOffset = Vector3.zero;
                followTarget.position = playerTransform.position;
            }
        }

        public void SetPlayerTarget(Transform newTarget)
        {
            playerTransform = newTarget;
            SnapToPlayer();
        }

        public void SetBoundsEnabled(bool enabled)
        {
            useBounds = enabled;
        }

        public void SetCameraBounds(Bounds bounds)
        {
            cameraBounds = bounds;
            useBounds = true;
        }

        private void OnDrawGizmosSelected()
        {
            if (!useBounds) return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(cameraBounds.center, cameraBounds.size);
            
            if (playerTransform != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(playerTransform.position, maxOffsetDistance);
            }
            
            if (followTarget != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(followTarget.position, 0.5f);
                
                if (playerTransform != null)
                {
                    Gizmos.DrawLine(playerTransform.position, followTarget.position);
                }
            }
        }

        private void OnDestroy()
        {
            if (followTarget != null)
            {
                Destroy(followTarget.gameObject);
            }
        }
    }
}