using System.Collections.Generic;
using UnityEngine;

namespace Loki.Combat.Hitbox
{
    public class AttackDetector : MonoBehaviour
    {
        [Header("Detection Settings")]
        [SerializeField]
        [Tooltip("Layers pouvant etre touches par les attaques")]
        private LayerMask targetLayers;

        [Header("Debug")]
        [SerializeField]
        [Tooltip("Affiche les zones de detection")]
        private bool showDebugGizmos = true;

        [SerializeField]
        [Tooltip("Couleur de la zone d'attaque")]
        private Color attackZoneColor = new Color(1f, 0f, 0f, 0.3f);

        private List<GameObject> detectedTargets;
        private Vector3 lastAttackPosition;
        private float lastAttackRange;
        private float lastAttackAngle;
        private Vector3 lastAttackDirection;
        private float debugDisplayTime = 0.5f;
        private float lastAttackTime;
        
        private bool lastAttackWasRectangle = false;
        private float lastRectangleLength;
        private float lastRectangleWidth;

        private void Awake()
        {
            detectedTargets = new List<GameObject>();
        }
        
        public List<GameObject> DetectTargets(Vector3 attackerPosition, Vector3 attackDirection, float range, float angle)
        {
            detectedTargets.Clear();
            
            lastAttackPosition = attackerPosition;
            lastAttackRange = range;
            lastAttackAngle = angle;
            lastAttackDirection = attackDirection.normalized;
            lastAttackTime = Time.time;
            lastAttackWasRectangle = false;
            
            Collider[] hitColliders = Physics.OverlapSphere(attackerPosition, range, targetLayers);

            foreach (Collider hitCollider in hitColliders)
            {
                if (angle >= 360f)
                {
                    if (!detectedTargets.Contains(hitCollider.gameObject))
                    {
                        detectedTargets.Add(hitCollider.gameObject);
                    }
                }
                else
                {
                    Vector3 directionToTarget = (hitCollider.transform.position - attackerPosition).normalized;
                    float angleToTarget = Vector3.Angle(attackDirection, directionToTarget);

                    if (angleToTarget <= angle / 2f)
                    {
                        if (!detectedTargets.Contains(hitCollider.gameObject))
                        {
                            detectedTargets.Add(hitCollider.gameObject);
                        }
                    }
                }
            }

            return detectedTargets;
        }
        
        public List<GameObject> DetectTargetsRectangular(Vector3 attackerPosition, Vector3 attackDirection, float length, float width)
        {
            detectedTargets.Clear();

            lastAttackPosition = attackerPosition;
            lastAttackDirection = attackDirection.normalized;
            lastAttackTime = Time.time;
            lastAttackWasRectangle = true;
            lastRectangleLength = length;
            lastRectangleWidth = width;

            Vector3 center = attackerPosition + attackDirection.normalized * (length / 2f);
            Vector3 halfExtents = new Vector3(width / 2f, 1f, length / 2f);
            Quaternion orientation = Quaternion.LookRotation(attackDirection);

            Collider[] hitColliders = Physics.OverlapBox(center, halfExtents, orientation, targetLayers);

            foreach (Collider hitCollider in hitColliders)
            {
                if (!detectedTargets.Contains(hitCollider.gameObject))
                {
                    detectedTargets.Add(hitCollider.gameObject);
                }
            }

            return detectedTargets;
        }
        
        public bool IsTargetInRange(Vector3 attackerPosition, Vector3 attackDirection, GameObject target, float range, float angle)
        {
            Vector3 directionToTarget = (target.transform.position - attackerPosition).normalized;
            float distance = Vector3.Distance(attackerPosition, target.transform.position);

            if (distance > range)
            {
                return false;
            }

            float angleToTarget = Vector3.Angle(attackDirection, directionToTarget);
            return angleToTarget <= angle / 2f;
        }
        
        public GameObject FindClosestTarget(Vector3 attackerPosition, Vector3 attackDirection, float range, float angle)
        {
            List<GameObject> targets = DetectTargets(attackerPosition, attackDirection, range, angle);

            if (targets.Count == 0)
            {
                return null;
            }

            GameObject closest = null;
            float closestDistance = float.MaxValue;

            foreach (GameObject target in targets)
            {
                float distance = Vector3.Distance(attackerPosition, target.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = target;
                }
            }

            return closest;
        }

        private void OnDrawGizmos()
        {
            if (!showDebugGizmos) return;
            
            if (Time.time - lastAttackTime < debugDisplayTime)
            {
                if (lastAttackWasRectangle)
                {
                    DrawRectangleGizmo(lastAttackPosition, lastAttackDirection, lastRectangleLength, lastRectangleWidth);
                }
                else
                {
                    Gizmos.color = attackZoneColor;
                    Gizmos.DrawWireSphere(lastAttackPosition, lastAttackRange);
                    
                    if (lastAttackAngle < 360f)
                    {
                        Gizmos.color = Color.red;
                        
                        Gizmos.DrawRay(lastAttackPosition, lastAttackDirection * lastAttackRange);
                        
                        Vector3 leftBound = Quaternion.Euler(0, -lastAttackAngle / 2f, 0) * lastAttackDirection;
                        Vector3 rightBound = Quaternion.Euler(0, lastAttackAngle / 2f, 0) * lastAttackDirection;

                        Gizmos.DrawRay(lastAttackPosition, leftBound * lastAttackRange);
                        Gizmos.DrawRay(lastAttackPosition, rightBound * lastAttackRange);
                    }
                }
            }
        }

        private void DrawRectangleGizmo(Vector3 origin, Vector3 direction, float length, float width)
        {
            Gizmos.color = new Color(0f, 0.5f, 1f, 0.5f);

            Vector3 forward = direction.normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

            Vector3 frontLeft = origin + forward * length - right * (width / 2f);
            Vector3 frontRight = origin + forward * length + right * (width / 2f);
            Vector3 backLeft = origin - right * (width / 2f);
            Vector3 backRight = origin + right * (width / 2f);
            
            Gizmos.DrawLine(backLeft, frontLeft);
            Gizmos.DrawLine(backRight, frontRight);
            Gizmos.DrawLine(frontLeft, frontRight);
            Gizmos.DrawLine(backLeft, backRight);
        }

        private void OnDrawGizmosSelected()
        {
            if (!showDebugGizmos) return;
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 5f);
        }
    }
}