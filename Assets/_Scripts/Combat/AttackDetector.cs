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

        private void OnDrawGizmosSelected()
        {
            if (!showDebugGizmos) return;
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 5f);
        }
        
        public List<GameObject> DetectTargetsRectangular(
            Vector3 attackerPosition,
            Vector3 attackDirection,
            float length,
            float width)
        {
            detectedTargets.Clear();

            lastAttackPosition = attackerPosition;
            lastAttackDirection = attackDirection.normalized;
            lastAttackRange = length;
            lastAttackAngle = 0f;
            lastAttackTime = Time.time;
            
            Vector3 center = attackerPosition + attackDirection.normalized * (length * 0.5f);
            
            Quaternion rotation = Quaternion.LookRotation(attackDirection);
            
            Vector3 halfExtents = new Vector3(width / 2f, 1f, length / 2f);

            Collider[] hitColliders = Physics.OverlapBox(center, halfExtents, rotation, targetLayers);

            foreach (Collider hit in hitColliders)
            {
                if (!detectedTargets.Contains(hit.gameObject))
                {
                    detectedTargets.Add(hit.gameObject);
                }
            }

            return detectedTargets;
        }

    }
}