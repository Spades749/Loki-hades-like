using System.Collections.Generic;
using UnityEngine;

namespace _Scripts.Core.GameState
{
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }

        [Header("Debug")]
        [SerializeField]
        [Tooltip("Affiche l'etat actuel dans l'inspecteur")]
        private GameStateType currentStateType;

        private GameState currentState;
        private Dictionary<GameStateType, GameState> states;

        public GameStateType CurrentStateType => currentStateType;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeStates();
        }
        
        private void InitializeStates()
        {
            states = new Dictionary<GameStateType, GameState>
            {
                { GameStateType.Bootstrap, new BootstrapState(this) },
                { GameStateType.MainMenu, new MainMenuState(this) },
                { GameStateType.Hub, new HubState(this) },
                { GameStateType.Combat, new CombatState(this) },
                { GameStateType.Paused, new PausedState(this) },
                { GameStateType.Loading, new LoadingState(this) }
            };
        }
        
        public void ChangeState(GameStateType newStateType)
        {
            if (currentStateType == newStateType)
            {
                Debug.LogWarning($"Tentative de changement vers l'etat actuel: {newStateType}");
                return;
            }

            currentState?.Exit();
            currentStateType = newStateType;
            currentState = states[newStateType];

            Debug.Log($"Changement d'etat: {newStateType}");
            
            currentState?.Enter();
        }
        
        private GameStateType previousState;

        public void PauseGame()
        {
            if (currentStateType != GameStateType.Paused)
            {
                previousState = currentStateType;
                ChangeState(GameStateType.Paused);
            }
        }

        public void ResumeGame()
        {
            if (currentStateType == GameStateType.Paused)
            {
                ChangeState(previousState);
            }
        }

        private void Update()
        {
            currentState?.Update();
        }

        private void FixedUpdate()
        {
            currentState?.FixedUpdate();
        }
    }
}