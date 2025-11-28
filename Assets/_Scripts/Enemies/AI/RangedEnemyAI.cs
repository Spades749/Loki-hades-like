using UnityEngine;

namespace _Scripts.Enemies.AI
{
    public class RangedEnemyAI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Types.RangedEnemy enemy;

        [Header("States")]
        [SerializeField]
        private AIState currentState = AIState.Idle;

        [Header("Animation")]
        [SerializeField]
        private Animator enemyAnimator;

        [Header("Combat Distances")]
        [SerializeField]
        private float optimalRange = 8f;

        [SerializeField]
        private float minRange = 4f;

        [Header("Debug")]
        [SerializeField]
        private bool debugMode = true;

        private Transform playerTransform;
        private float stateTimer = 0f;

        public enum AIState
        {
            Idle,
            Approaching,
            Attacking,
            Retreating
        }

        private void Awake()
        {
            if (enemy == null)
            {
                enemy = GetComponent<Types.RangedEnemy>();
            }

            if (enemy == null)
            {
                Debug.LogError($"RangedEnemy non trouve sur {gameObject.name}");
                enabled = false;
            }
        }

        private void Start()
        {
            FindPlayer();

            if (playerTransform == null)
            {
                Debug.LogError($"{gameObject.name} : Joueur non trouve, AI desactivee");
                enabled = false;
                return;
            }
            
            if (enemy.NavAgent != null)
            {
                enemy.NavAgent.stoppingDistance = (minRange + optimalRange) / 2f;
            }

            if (debugMode)
            {
                Debug.Log($"{gameObject.name} : RangedAI initialisee, cible = {playerTransform.name}");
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

                case AIState.Approaching:
                    UpdateApproachingState();
                    break;

                case AIState.Attacking:
                    UpdateAttackingState();
                    break;

                case AIState.Retreating:
                    UpdateRetreatingState();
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
                }
            }
        }

        private void UpdateIdleState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= 15f)
            {
                ChangeState(AIState.Approaching);
            }

            if (debugMode && stateTimer > 2f)
            {
                stateTimer = 0f;
            }
        }

        private void UpdateApproachingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distanceToPlayer < minRange)
            {
                ChangeState(AIState.Retreating);
                return;
            }
            
            if (distanceToPlayer >= minRange && distanceToPlayer <= optimalRange * 1.2f)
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
                stateTimer = 0f;
            }
        }

        private void UpdateAttackingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distanceToPlayer < minRange)
            {
                ChangeState(AIState.Retreating);
                return;
            }
            else if (distanceToPlayer > optimalRange * 1.5f)
            {
                ChangeState(AIState.Approaching);
                return;
            }
            
            enemy.StopMovement();
            enemy.AttackPlayer();

            if (debugMode && stateTimer > 1f)
            {
                stateTimer = 0f;
            }
        }

        private void UpdateRetreatingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            enemy.MaintainOptimalDistance();
            
            if (distanceToPlayer >= minRange * 1.2f && distanceToPlayer <= optimalRange)
            {
                ChangeState(AIState.Attacking);
            }

            if (debugMode && stateTimer > 1f)
            {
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

            if (enemyAnimator != null)
            {
                if (newState == AIState.Approaching)
                {
                    enemyAnimator.SetTrigger("Approaching");
                }
                else if (newState == AIState.Attacking)
                {
                    enemyAnimator.SetTrigger("Attack");
                }
                else if (newState == AIState.Retreating)
                {
                    enemyAnimator.SetTrigger("Retreating");
                }
            }

            if (debugMode)
            {
                Debug.Log($"{enemy.name} change d'etat : {oldState} -> {newState}");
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

                case AIState.Approaching:
                    if (enemy.NavAgent != null && !enemy.NavAgent.enabled)
                    {
                        enemy.NavAgent.enabled = true;
                    }
                    break;

                case AIState.Attacking:
                    enemy.StopMovement();
                    break;

                case AIState.Retreating:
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

            Gizmos.color = currentState == AIState.Attacking ? Color.blue : Color.gray;
            Gizmos.DrawLine(transform.position, playerTransform.position);

            Gizmos.color = new Color(0f, 0f, 1f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, 15f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, optimalRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, minRange);
        }
    }
}