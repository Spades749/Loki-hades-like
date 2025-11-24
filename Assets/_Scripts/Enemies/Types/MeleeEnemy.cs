using UnityEngine;
using Loki.Player.Health;

namespace Loki.Enemies.Types
{
    public class MeleeEnemy : BaseEnemy
    {
        [Header("Melee Settings")]
        [SerializeField]
        [Tooltip("Angle d'attaque (cone devant l'ennemi)")]
        private float attackAngle = 60f;

        protected override void PerformAttack()
        {
            if (playerTarget == null) return;
            
            Vector3 directionToPlayer = GetDirectionToPlayer();
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

            if (angleToPlayer > attackAngle / 2f)
            {
                Debug.Log("Joueur hors de l'angle d'attaque");
                return;
            }
            
            PlayAttackAnimation();
            
            PlayerHealth playerHealth = playerTarget.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(enemyData.AttackDamage);
                Debug.Log($"{enemyData.EnemyName} attaque le joueur pour {enemyData.AttackDamage} degats");
            }
        }
        
        public void RotateTowardsPlayer()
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
                    Time.deltaTime * 5f
                );
            }
        }

        private void Update()
        {
            if (!isDead)
            {
                RotateTowardsPlayer();
            }
        }
    }
}