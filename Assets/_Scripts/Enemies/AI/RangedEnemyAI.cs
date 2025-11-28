using UnityEngine;

namespace _Scripts.Enemies.AI
{
    public class RangedEnemyAI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Composant RangedEnemy")]
        private Types.RangedEnemy enemy;

        [Header("States")]
        [SerializeField]
        [Tooltip("Etat actuel de l'IA (pour debug)")]
        private AIState currentState = AIState.Idle;

        [Header("Animation")]
        [SerializeField]
        private Animator enemyAnimator;

        [Header("Debug")]
        [SerializeField]
        [Tooltip("Active les logs de debug")]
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
                Debug.LogError($"{gameObject.name}: Joueur non trouve, AI desactivee");
                enabled = false;
                return;
            }

            if (debugMode)
            {
                Debug.Log($"{gameObject.name}: RangedAI initialisee, cible = {playerTransform.name}");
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
                    Debug.Log($"{gameObject.name}: Joueur trouve via tag");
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

            if (debugMode && stateTimer > 1f)
            {
                Debug.Log($"{gameObject.name}: Idle - Distance: {distanceToPlayer:F1}");
                stateTimer = 0f;
            }
        }

        private void UpdateApproachingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= 4f)
            {
                ChangeState(AIState.Retreating);
                return;
            }

            if (distanceToPlayer <= 8f && distanceToPlayer > 4f)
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
                Debug.Log($"{gameObject.name}: Approaching - Distance: {distanceToPlayer:F1}");
                stateTimer = 0f;
            }
        }

        private void UpdateAttackingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            enemy.MaintainOptimalDistance();

            enemy.AttackPlayer();

            if (distanceToPlayer < 4f)
            {
                ChangeState(AIState.Retreating);
            }
            else if (distanceToPlayer > 12f)
            {
                ChangeState(AIState.Approaching);
            }

            if (debugMode && stateTimer > 1f)
            {
                Debug.Log($"{gameObject.name}: Attacking - Distance: {distanceToPlayer:F1}");
                stateTimer = 0f;
            }
        }

        private void UpdateRetreatingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            enemy.MaintainOptimalDistance();

            if (distanceToPlayer >= 6f)
            {
                ChangeState(AIState.Attacking);
            }

            if (debugMode && stateTimer > 1f)
            {
                Debug.Log($"{gameObject.name}: Retreating - Distance: {distanceToPlayer:F1}");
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

                case AIState.Approaching:
                    if (enemy.NavAgent != null && !enemy.NavAgent.enabled)
                    {
                        enemy.NavAgent.enabled = true;
                    }
                    break;

                case AIState.Attacking:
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
            Gizmos.DrawWireSphere(transform.position, 8f);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 4f);
        }
    }
}