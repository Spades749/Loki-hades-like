using UnityEngine;

namespace _Scripts.Camera
{
    [CreateAssetMenu(fileName = "CameraSettings", menuName = "Loki/Camera/Camera Settings")]
    public class CameraSettings : ScriptableObject
    {
        [Header("Follow Settings")]
        [SerializeField]
        private float cameraDistance = 15f;

        [SerializeField]
        [Range(0f, 90f)]
        private float cameraAngle = 45f;

        [SerializeField]
        private float cameraHeight = 10f;

        [Header("Cursor Offset")]
        [SerializeField]
        private float maxCursorOffset = 3f;

        [SerializeField]
        private float offsetSmoothSpeed = 5f;

        [SerializeField]
        [Range(0f, 1f)]
        private float cursorInfluence = 0.5f;

        [Header("Damping")]
        [SerializeField]
        private Vector3 damping = new Vector3(1f, 1f, 1f);

        [Header("Field of View")]
        [SerializeField]
        [Range(30f, 90f)]
        private float fieldOfView = 60f;

        [Header("Bounds")]
        [SerializeField]
        private bool useBounds = false;

        [SerializeField]
        private Vector3 boundsSize = new Vector3(50f, 0f, 50f);
        
        public float CameraDistance => cameraDistance;
        public float CameraAngle => cameraAngle;
        public float CameraHeight => cameraHeight;
        public float MaxCursorOffset => maxCursorOffset;
        public float OffsetSmoothSpeed => offsetSmoothSpeed;
        public float CursorInfluence => cursorInfluence;
        public Vector3 Damping => damping;
        public float FieldOfView => fieldOfView;
        public bool UseBounds => useBounds;
        public Vector3 BoundsSize => boundsSize;
        
        public Vector3 GetCameraOffset()
        {
            float angleRad = cameraAngle * Mathf.Deg2Rad;
            float horizontalDistance = cameraDistance * Mathf.Cos(angleRad);
            float verticalDistance = cameraDistance * Mathf.Sin(angleRad);

            return new Vector3(0f, verticalDistance, -horizontalDistance);
        }
        
        private void OnValidate()
        {
            cameraDistance = Mathf.Max(1f, cameraDistance);
            cameraHeight = Mathf.Max(0f, cameraHeight);
            maxCursorOffset = Mathf.Max(0f, maxCursorOffset);
            offsetSmoothSpeed = Mathf.Max(0.1f, offsetSmoothSpeed);
        }
    }
}