using UnityEngine;
using UnityEngine.AI;

namespace Loki.Enemies.AI
{
    public class SimpleEnemyAI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Composant BaseEnemy")]
        private Types.BaseEnemy enemy;

        [Header("States")]
        [SerializeField]
        [Tooltip("Etat actuel de l'IA (pour debug)")]
        private AIState currentState = AIState.Idle;

        
        [Header("Animation")]
        [SerializeField]
        
        private Animator enemieAnimator;
        
       
        
        
        [Header("Debug")]
        [SerializeField]
        [Tooltip("Active les logs de debug")]
        private bool debugMode = true;

        private Transform playerTransform;
        private float stateTimer = 0f;
        
        public enum AIState
        {
            Idle,
            Chasing,
            Attacking
        }

        private void Awake()
        {
            if (enemy == null)
            {
                enemy = GetComponent<Types.BaseEnemy>();
            }

            if (enemy == null)
            {
                Debug.LogError($"BaseEnemy non trouve sur {gameObject.name}");
                enabled = false;
            }
        }

        private void Start()
        {
            FindPlayer();

            if (playerTransform == null)
            {
                Debug.LogError($"{gameObject.name}: Joueur non trouve, AI desactivee");
                enabled = false;
                return;
            }

            if (debugMode)
            {
                Debug.Log($"{gameObject.name}: AI initialisee, cible = {playerTransform.name}");
            }
        }

        private void Update()
        {
            if (enemy.IsDead || playerTransform == null)
            {
                return;
            }

            stateTimer += Time.deltaTime;
            
            
            switch (currentState)
            {
                case AIState.Idle:
                    UpdateIdleState();
                    break;

                case AIState.Chasing:
                    UpdateChasingState();
                    break;

                case AIState.Attacking:
                    UpdateAttackingState();
                    break;
            }
        }
        
        private void FindPlayer()
        {
            playerTransform = enemy.PlayerTarget;
            
            if (playerTransform == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerTransform = player.transform;
                    Debug.Log($"{gameObject.name}: Joueur trouve via tag");
                }
            }
        }
        
        private void UpdateIdleState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distanceToPlayer <= 15f)
            {
                ChangeState(AIState.Chasing);
            }
            
            if (debugMode && stateTimer > 1f)
            {
                Debug.Log($"{gameObject.name}: Idle - Distance to player: {distanceToPlayer:F1}");
                stateTimer = 0f;
            }
        }
        
        private void UpdateChasingState()
        {
            
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= enemy.NavAgent.stoppingDistance + 0.5f)
            {
                ChangeState(AIState.Attacking);
                return;
            }

            enemy.MoveToPlayer();
            
            if (distanceToPlayer > 20f)
            {
                ChangeState(AIState.Idle);
            }
            
            if (debugMode && stateTimer > 1f)
            {
                Debug.Log($"{gameObject.name}: Chasing - Distance: {distanceToPlayer:F1}, NavAgent speed: {enemy.NavAgent.speed}");
                stateTimer = 0f;
            }
        }
        
        private void UpdateAttackingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            
            enemy.StopMovement();
            enemy.AttackPlayer();
            
            
            if (distanceToPlayer > enemy.NavAgent.stoppingDistance + 1.5f)
            {
                ChangeState(AIState.Chasing);
            }
            
            if (debugMode && stateTimer > 1f)
            {
                Debug.Log($"{gameObject.name}: Attacking - Distance: {distanceToPlayer:F1}");
                stateTimer = 0f;
            }
        }
        
        private void ChangeState(AIState newState)
        {
            if (currentState == newState) return;

            ExitState(currentState);

            AIState oldState = currentState;
            currentState = newState;
            stateTimer = 0f;
            if (newState == AIState.Chasing)
            {
                enemieAnimator.SetTrigger("Chaising");
                
            }
            else if (newState == AIState.Attacking)
            {
                enemieAnimator.SetTrigger("Attack");
            }


            if (debugMode)
            {
                Debug.Log($"{enemy.name} change d'etat: {oldState} -> {newState}");
            }

            EnterState(newState);
        }

        private void EnterState(AIState state)
        {
            switch (state)
            {
                case AIState.Idle:
                    enemy.StopMovement();
                    break;

                case AIState.Chasing:
                    if (enemy.NavAgent != null && !enemy.NavAgent.enabled)
                    {
                        enemy.NavAgent.enabled = true;
                    }
                    break;

                case AIState.Attacking:
                    enemy.StopMovement();
                    break;
            }
        }

        private void ExitState(AIState state)
        {

        }

        public void ForceState(AIState state)
        {
            ChangeState(state);
        }

        public void SetAIEnabled(bool enabled)
        {
            this.enabled = enabled;

            if (!enabled)
            {
                enemy.StopMovement();
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (playerTransform == null) return;
            
            Gizmos.color = currentState == AIState.Chasing ? Color.yellow : Color.gray;
            Gizmos.DrawLine(transform.position, playerTransform.position);
            
            Gizmos.color = new Color(1f, 1f, 0f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, 15f);
            
            if (enemy != null && enemy.NavAgent != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, enemy.NavAgent.stoppingDistance + 0.5f);
            }
        }
    }
}