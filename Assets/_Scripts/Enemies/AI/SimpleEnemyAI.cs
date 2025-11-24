using UnityEngine;

namespace Loki.Enemies.AI
{
    /// <summary>
    /// Controleur d'IA simple pour les ennemis.
    /// Gere la detection, la poursuite et l'attaque.
    /// Version simplifiee avant l'implementation du Behavior Tree Unity.
    /// </summary>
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

        private Transform playerTransform;
        private float stateTimer = 0f;

        // Etats possibles de l'IA
        public enum AIState
        {
            Idle,       // Attente
            Chasing,    // Poursuite du joueur
            Attacking   // Attaque
        }

        private void Awake()
        {
            if (enemy == null)
            {
                enemy = GetComponent<Types.BaseEnemy>();
            }
        }

        private void Start()
        {
            playerTransform = enemy.PlayerTarget;
        }

        private void Update()
        {
            if (enemy.IsDead || playerTransform == null) return;

            stateTimer += Time.deltaTime;

            // Machine a etats simple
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

        /// <summary>
        /// Etat d'attente
        /// </summary>
        private void UpdateIdleState()
        {
            // Detecte le joueur
            if (enemy.IsPlayerInRange(enemy.NavAgent.stoppingDistance + 15f))
            {
                ChangeState(AIState.Chasing);
            }
        }

        /// <summary>
        /// Etat de poursuite
        /// </summary>
        private void UpdateChasingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            // Si a portee d'attaque, passe en mode attaque
            if (distanceToPlayer <= enemy.NavAgent.stoppingDistance + 0.5f)
            {
                ChangeState(AIState.Attacking);
                return;
            }

            // Sinon continue de poursuivre
            enemy.MoveToPlayer();

            // Si le joueur s'eloigne trop, retourne en idle
            if (distanceToPlayer > enemy.NavAgent.stoppingDistance + 20f)
            {
                ChangeState(AIState.Idle);
            }
        }

        /// <summary>
        /// Etat d'attaque
        /// </summary>
        private void UpdateAttackingState()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            // Arrete le mouvement pour attaquer
            enemy.StopMovement();

            // Attaque le joueur
            enemy.AttackPlayer();

            // Si le joueur s'eloigne, retourne en poursuite
            if (distanceToPlayer > enemy.NavAgent.stoppingDistance + 1.5f)
            {
                ChangeState(AIState.Chasing);
            }
        }

        /// <summary>
        /// Change l'etat de l'IA
        /// </summary>
        private void ChangeState(AIState newState)
        {
            if (currentState == newState) return;
            
            ExitState(currentState);
            
            currentState = newState;
            stateTimer = 0f;

            Debug.Log($"{enemy.name} change d'etat: {newState}");
            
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
    }
}