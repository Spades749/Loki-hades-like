using _Scripts.Player.Combat;
using _Scripts.Player.Stats;
using _Scripts.Progression.Currency;
using UnityEngine;
using UnityEngine.AI;

namespace _Scripts.Enemies.Types
{
    [RequireComponent(typeof(NavMeshAgent))]
    public abstract class BaseEnemy : MonoBehaviour, IDamageable
    {
        [Header("Enemy Data")]
        [SerializeField]
        protected EnemyData enemyData;

        [Header("References")]
        [SerializeField]
        protected Transform playerTarget;

        protected NavMeshAgent navAgent;
        protected Animator animator;
        
        protected float currentHealth;
        protected bool isDead = false;
        
        protected float lastAttackTime = -999f;
        
        public bool IsDead => isDead;
        public float CurrentHealth => currentHealth;
        public float MaxHealth => enemyData != null ? enemyData.MaxHealth : 100f;
        public Transform PlayerTarget => playerTarget;
        public NavMeshAgent NavAgent => navAgent;

        protected virtual void Awake()
        {
            navAgent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();

            InitializeEnemy();
        }

        protected virtual void Start()
        {
            FindPlayer();
        }
        
        protected virtual void InitializeEnemy()
        {
            if (enemyData == null)
            {
                Debug.LogError($"EnemyData non assigne sur {gameObject.name}");
                return;
            }

            currentHealth = enemyData.MaxHealth;
            
            if (navAgent != null)
            {
                navAgent.speed = enemyData.MoveSpeed;
            }
        }
        
        public virtual void ApplyDifficultyScaling(float multiplier)
        {
            if (enemyData == null || multiplier <= 0f) return;
            
            float scaledMaxHealth = enemyData.MaxHealth * multiplier;
            currentHealth = scaledMaxHealth;
        }

        protected virtual void FindPlayer()
        {
            if (playerTarget == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerTarget = player.transform;
                }
                else
                {
                    Debug.LogWarning("Joueur non trouve pour l'ennemi");
                }
            }
        }
        
        public virtual void TakeDamage(float damage)
        {
            if (isDead) return;
            
            float finalDamage = DamageCalculator.ApplyDefense(damage, enemyData.Defense);
            currentHealth -= finalDamage;
            
            PlayHitAnimation();
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
        public virtual void Die()
        {
            if (isDead) return;

            isDead = true;
            
            PlayDeathAnimation();
            
            if (navAgent != null)
            {
                navAgent.enabled = false;
            }
            
            DropGold();
            
            Destroy(gameObject);
        }
        
        public virtual void AttackPlayer()
        {
            if (isDead || playerTarget == null) return;
            
            if (Time.time < lastAttackTime + enemyData.AttackCooldown)
            {
                return;
            }
            
            float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
            if (distanceToPlayer > enemyData.AttackRange)
            {
                return;
            }
            
            PerformAttack();

            lastAttackTime = Time.time;
        }
        
        protected abstract void PerformAttack();

        public virtual void MoveToPlayer()
        {
            if (isDead || playerTarget == null || navAgent == null) return;

            navAgent.SetDestination(playerTarget.position);
        }
        
        public virtual void StopMovement()
        {
            if (navAgent != null && navAgent.enabled)
            {
                navAgent.ResetPath();
            }
        }
        
        protected virtual void DropGold()
        {
            if (enemyData == null || enemyData.GoldDropPrefab == null) return;

            GameObject goldDrop = Instantiate(
                enemyData.GoldDropPrefab,
                transform.position + Vector3.up * 0.5f,
                Quaternion.identity
            );

            var goldPickup = goldDrop.GetComponent<GoldPickup>();
            if (goldPickup != null)
            {
                goldPickup.SetGoldAmount(enemyData.GoldDropAmount);
            }
        }
        
        protected virtual void PlayHitAnimation()
        {
            if (animator != null)
            {
                animator.SetTrigger("Hit");
            }
        }
        
        protected virtual void PlayDeathAnimation()
        {
            if (animator != null)
            {
                animator.SetTrigger("Death");
            }
        }
        
        protected virtual void PlayAttackAnimation()
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }
        }
        
        public virtual bool IsPlayerInRange(float range)
        {
            if (playerTarget == null) return false;

            float distance = Vector3.Distance(transform.position, playerTarget.position);
            return distance <= range;
        }
        
        public virtual Vector3 GetDirectionToPlayer()
        {
            if (playerTarget == null) return Vector3.forward;

            return (playerTarget.position - transform.position).normalized;
        }
        
        public virtual void SetEnemyData(EnemyData data)
        {
            if (data == null)
            {
                Debug.LogError($"Tentative d'assigner un EnemyData null à {gameObject.name}");
                return;
            }

            enemyData = data;
            
            InitializeEnemy();
    
            Debug.Log($"{gameObject.name}: EnemyData '{data.EnemyName}' assigné avec succès");
        }

        protected virtual void OnDrawGizmosSelected()
        {
            if (enemyData == null) return;
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, enemyData.AttackRange);
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, enemyData.DetectionRange);
        }
    }
}