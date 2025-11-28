using _Scripts.Enemies.Waves;
using _Scripts.SaveSystem.SaveManager;
using UnityEngine;

namespace _Scripts.Core.GameState
{
    public class BootstrapState : GameState
    {
        public BootstrapState(GameStateManager stateManager) : base(stateManager) { }

        public override void Enter()
        {
            Debug.Log("Initialisation du jeu...");
        }
    }
    
    public class MainMenuState : GameState
    {
        public MainMenuState(GameStateManager stateManager) : base(stateManager) { }

        public override void Enter()
        {
            Debug.Log("Entree dans le menu principal");
            Time.timeScale = 1f;
        }
    }
    
    public class HubState : GameState
    {
        public HubState(GameStateManager stateManager) : base(stateManager) { }

        public override void Enter()
        {
            Debug.Log("Entree dans le Hub (Midgard)");
            Time.timeScale = 1f;
            
            // Ne sauvegarde que si une partie est active
            if (SaveManager.Instance != null && SaveManager.Instance.HasActiveSave)
            {
                SaveManager.Instance.SaveGame();
            }
            else
            {
                Debug.Log("Pas de sauvegarde active - saut de la sauvegarde automatique");
            }
        }

        public override void Exit()
        {
            Debug.Log("Sortie du Hub");
        }
    }
    
    public class CombatState : GameState
    {
        public CombatState(GameStateManager stateManager) : base(stateManager) { }

        public override void Enter()
        {
            Debug.Log("Entree en combat");
            Time.timeScale = 1f;
            
            WaveManager.Instance?.StartWaves();
        }

        public override void Exit()
        {
            Debug.Log("Fin du combat");
            
            WaveManager.Instance?.StopWaves();
        }
    }

    public class PausedState : GameState
    {
        public PausedState(GameStateManager stateManager) : base(stateManager) { }

        public override void Enter()
        {
            Debug.Log("Jeu en pause");
            Time.timeScale = 0f;
        }

        public override void Exit()
        {
            Debug.Log("Reprise du jeu");
            Time.timeScale = 1f;
        }
    }
    
    public class LoadingState : GameState
    {
        public LoadingState(GameStateManager stateManager) : base(stateManager) { }

        public override void Enter()
        {
            Debug.Log("Chargement en cours...");
            Time.timeScale = 1f;
        }
    }
}