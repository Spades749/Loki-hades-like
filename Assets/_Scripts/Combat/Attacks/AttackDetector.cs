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

        [SerializeField]
        [Tooltip("Nombre de rayons pour la detection")]
        private int rayCount = 5;

        [Header("Debug")]
        [SerializeField]
        [Tooltip("Affiche les rayons de detection")]
        private bool showDebugRays = true;
        
        private RaycastHit[] raycastHits;
        private List<GameObject> detectedTargets;

        private void Awake()
        {
            raycastHits = new RaycastHit[rayCount * 2]; // Buffer suffisant
            detectedTargets = new List<GameObject>();
        }
        
        public List<GameObject> DetectTargets(Vector3 attackerPosition, Vector3 attackDirection, float range, float angle)
        {
            detectedTargets.Clear();
            
            if (angle >= 360f)
            {
                DetectTargetsSpherical(attackerPosition, range);
            }
            else
            {
                DetectTargetsConical(attackerPosition, attackDirection, range, angle);
            }

            return detectedTargets;
        }
        
        private void DetectTargetsSpherical(Vector3 center, float radius)
        {
            Collider[] hitColliders = Physics.OverlapSphere(center, radius, targetLayers);

            foreach (Collider hitCollider in hitColliders)
            {
                if (!detectedTargets.Contains(hitCollider.gameObject))
                {
                    detectedTargets.Add(hitCollider.gameObject);
                }
            }
        }
        
        private void DetectTargetsConical(Vector3 origin, Vector3 direction, float range, float angle)
        {
            float halfAngle = angle / 2f;
            
            for (int i = 0; i < rayCount; i++)
            {
                float currentAngle = Mathf.Lerp(-halfAngle, halfAngle, (float)i / (rayCount - 1));
                
                Vector3 rayDirection = Quaternion.Euler(0, currentAngle, 0) * direction;
                
                if (Physics.Raycast(origin, rayDirection, out RaycastHit hit, range, targetLayers))
                {
                    if (!detectedTargets.Contains(hit.collider.gameObject))
                    {
                        detectedTargets.Add(hit.collider.gameObject);
                    }

                    if (showDebugRays)
                    {
                        Debug.DrawLine(origin, hit.point, Color.red, 0.5f);
                    }
                }
                else if (showDebugRays)
                {
                    Debug.DrawRay(origin, rayDirection * range, Color.green, 0.5f);
                }
            }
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

        private void OnDrawGizmosSelected()
        {
            if (!showDebugRays) return;
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 5f);
        }
    }
}