using _Scripts.Player.Health;
using UnityEngine;

namespace _Scripts.Enemies.Types
{
    public class RangedEnemy : BaseEnemy
    {
        [Header("Ranged Settings")]
        [SerializeField]
        [Tooltip("Prefab du projectile")]
        private GameObject projectilePrefab;

        [SerializeField]
        [Tooltip("Point de spawn du projectile (ex: main, arc)")]
        private Transform projectileSpawnPoint;

        [SerializeField]
        [Tooltip("Vitesse du projectile")]
        private float projectileSpeed = 15f;

        [SerializeField]
        [Tooltip("Duree de vie du projectile (secondes)")]
        private float projectileLifetime = 5f;

        [Header("Ranged Behavior")]
        [SerializeField]
        [Tooltip("Distance ideale de combat")]
        private float optimalRange = 8f;

        [SerializeField]
        [Tooltip("Distance minimale avant de reculer")]
        private float minRange = 4f;

        [SerializeField]
        [Tooltip("Layer du joueur pour detection de ligne de vue")]
        private LayerMask targetLayer;

        [SerializeField]
        [Tooltip("Layer des obstacles pour ligne de vue")]
        private LayerMask obstacleLayer;

        protected override void PerformAttack()
        {
            if (playerTarget == null)
            {
                Debug.LogWarning($"{gameObject.name}: playerTarget est null");
                return;
            }

            if (projectilePrefab == null)
            {
                Debug.LogError($"{gameObject.name}: projectilePrefab non assigne");
                return;
            }

            if (!HasLineOfSight())
            {
                Debug.Log($"{gameObject.name}: Pas de ligne de vue vers le joueur");
                return;
            }

            RotateTowardsPlayer();
            
            PlayAttackAnimation();
            
            SpawnProjectile();
        }

        private void SpawnProjectile()
        {
            Transform spawnPoint = projectileSpawnPoint != null ? projectileSpawnPoint : transform;
            
            Vector3 spawnPosition = spawnPoint.position;
            Vector3 direction = GetDirectionToPlayer();

            GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.LookRotation(direction));
            
            EnemyProjectile projectileScript = projectile.GetComponent<EnemyProjectile>();
            if (projectileScript != null)
            {
                projectileScript.Initialize(direction, projectileSpeed, enemyData.AttackDamage, projectileLifetime);
            }
            else
            {
                Rigidbody rb = projectile.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = direction * projectileSpeed;
                }

                Destroy(projectile, projectileLifetime);
            }

            Debug.Log($"{enemyData.EnemyName} tire un projectile vers le joueur");
        }

        private bool HasLineOfSight()
        {
            if (playerTarget == null) return false;

            Vector3 directionToPlayer = playerTarget.position - transform.position;
            float distanceToPlayer = directionToPlayer.magnitude;

            int combinedLayerMask = targetLayer | obstacleLayer;

            if (Physics.Raycast(transform.position + Vector3.up * 1f, directionToPlayer, out RaycastHit hit, distanceToPlayer, combinedLayerMask))
            {
                return hit.transform == playerTarget;
            }

            return false;
        }

        private void RotateTowardsPlayer()
        {
            if (playerTarget == null || isDead) return;

            Vector3 direction = GetDirectionToPlayer();
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    Time.deltaTime * 8f
                );
            }
        }

        public void MaintainOptimalDistance()
        {
            if (playerTarget == null || navAgent == null || isDead) return;

            float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

            if (distanceToPlayer < minRange)
            {
                MoveAwayFromPlayer();
            }
            else if (distanceToPlayer > optimalRange * 1.5f)
            {
                MoveToPlayer();
            }
            else
            {
                StopMovement();
            }
        }

        private void MoveAwayFromPlayer()
        {
            if (navAgent == null || playerTarget == null) return;

            Vector3 directionAway = (transform.position - playerTarget.position).normalized;
            Vector3 retreatPosition = transform.position + directionAway * 3f;

            navAgent.SetDestination(retreatPosition);
        }

        private void Update()
        {
            if (!isDead)
            {
                RotateTowardsPlayer();
            }
        }

        private void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, optimalRange);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, minRange);

            if (playerTarget != null && Application.isPlaying)
            {
                bool hasLOS = HasLineOfSight();
                Gizmos.color = hasLOS ? Color.green : Color.red;
                Gizmos.DrawLine(transform.position + Vector3.up * 1f, playerTarget.position);
            }
        }
    }
}