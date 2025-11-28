using _Scripts.Player.Health;
using UnityEngine;

namespace _Scripts.Enemies.Types
{
    public class RangedEnemy : BaseEnemy
    {
        [Header("Ranged Settings")]
        [SerializeField]
        private GameObject projectilePrefab;

        [SerializeField]
        private Transform projectileSpawnPoint;

        [SerializeField]
        private float projectileSpeed = 15f;

        [SerializeField]
        private float projectileLifetime = 5f;

        [Header("Ranged Behavior")]
        [SerializeField]
        private float optimalRange = 8f;

        [SerializeField]
        private float minRange = 4f;

        [Header("Line of Sight - OPTIONNEL")]
        [SerializeField]
        private bool enableLineOfSightCheck = false;

        [SerializeField]
        private float maxLOSCheckDistance = 20f;

        protected override void PerformAttack()
        {
            if (playerTarget == null)
            {
                Debug.LogWarning($"{gameObject.name} : playerTarget est null");
                return;
            }

            if (enemyData == null)
            {
                Debug.LogError($"{gameObject.name} : enemyData est null dans PerformAttack!");
                return;
            }

            if (projectilePrefab == null)
            {
                Debug.LogError($"{gameObject.name} : projectilePrefab non assigne");
                return;
            }
            
            if (enableLineOfSightCheck && !HasLineOfSight())
            {
                Debug.Log($"{gameObject.name} : Pas de ligne de vue vers le joueur");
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
            
            Vector3 targetPosition = playerTarget.position + Vector3.up * 1f;
            Vector3 direction = (targetPosition - spawnPosition).normalized;

            GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.LookRotation(direction));
            
            Debug.DrawRay(spawnPosition, direction * 20f, Color.red, 2f);
            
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
                else
                {
                    Debug.LogWarning($"{gameObject.name} : Projectile n'a ni EnemyProjectile ni Rigidbody !");
                }

                Destroy(projectile, projectileLifetime);
            }
        }
        
        private bool HasLineOfSight()
        {
            if (playerTarget == null) return false;

            Vector3 startPosition = transform.position + Vector3.up * 1.5f;
            Vector3 directionToPlayer = (playerTarget.position - startPosition).normalized;
            float distanceToPlayer = Vector3.Distance(startPosition, playerTarget.position);
            
            if (Physics.SphereCast(startPosition, 0.3f, directionToPlayer, out RaycastHit hit, 
                Mathf.Min(distanceToPlayer, maxLOSCheckDistance)))
            {
                bool isPlayer = hit.transform == playerTarget || hit.transform.CompareTag("Player");
                
                Color debugColor = isPlayer ? Color.green : Color.red;
                Debug.DrawRay(startPosition, directionToPlayer * hit.distance, debugColor, 0.2f);
                
                return isPlayer;
            }
            
            Debug.DrawRay(startPosition, directionToPlayer * distanceToPlayer, Color.green, 0.2f);
            return true;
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
                Gizmos.color = enableLineOfSightCheck && HasLineOfSight() ? Color.green : Color.yellow;
                Gizmos.DrawLine(transform.position + Vector3.up * 1.5f, playerTarget.position);
            }
        }
    }
}