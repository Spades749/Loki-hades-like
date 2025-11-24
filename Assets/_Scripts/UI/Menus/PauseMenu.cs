using UnityEngine;
using UnityEngine.UI;
using Loki.Core.GameState;
using Loki.Core.SceneManagement;

namespace Loki.UI.Menus
{
    public class PauseMenu : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        [Tooltip("Panel principal du menu pause")]
        private GameObject pauseMenuPanel;

        [SerializeField]
        [Tooltip("Panel des options")]
        private GameObject optionsPanel;

        [Header("Buttons")]
        [SerializeField]
        private Button resumeButton;

        [SerializeField]
        private Button optionsButton;

        [SerializeField]
        private Button returnToHubButton;

        [SerializeField]
        private Button returnToMenuButton;

        [SerializeField]
        private Button quitButton;

        private bool isPaused = false;
        
        public bool IsPaused => isPaused;

        private void Awake()
        {
            SetupButtons();
            HidePauseMenu();
        }

        private void Start()
        {
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(false);
            }
        }
        
        private void SetupButtons()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(Resume);
            }

            if (optionsButton != null)
            {
                optionsButton.onClick.AddListener(OpenOptions);
            }

            if (returnToHubButton != null)
            {
                returnToHubButton.onClick.AddListener(ReturnToHub);
            }

            if (returnToMenuButton != null)
            {
                returnToMenuButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        private void Update()
        {
            if (GameStateManager.Instance != null)
            {
                bool shouldBePaused = GameStateManager.Instance.CurrentStateType == GameStateType.Paused;
                
                if (shouldBePaused && !isPaused)
                {
                    ShowPauseMenu();
                }
                else if (!shouldBePaused && isPaused)
                {
                    HidePauseMenu();
                }
            }
        }
        
        public void ShowPauseMenu()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(true);
            }

            isPaused = true;
            Time.timeScale = 0f;

            Debug.Log("Jeu en pause");
        }
        
        public void HidePauseMenu()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }
            
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(false);
            }

            isPaused = false;
            Time.timeScale = 1f;

            Debug.Log("Jeu repris");
        }

        public void Resume()
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.ResumeGame();
            }

            HidePauseMenu();
        }
        
        public void OpenOptions()
        {
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(true);
            }

            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }

            Debug.Log("Options ouvertes");
        }

        public void CloseOptions()
        {
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(false);
            }

            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(true);
            }

            Debug.Log("Options fermees");
        }
        
        public void ReturnToHub()
        {
            Time.timeScale = 1f;

            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneName.Hub_Midgard, GameStateType.Hub);
            }

            Debug.Log("Retour au Hub");
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;

            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneName.MainMenu, GameStateType.MainMenu);
            }

            Debug.Log("Retour au menu principal");
        }
        
        public void QuitGame()
        {
            Debug.Log("Fermeture du jeu");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        
        public void TogglePause()
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                if (GameStateManager.Instance != null)
                {
                    GameStateManager.Instance.PauseGame();
                }
                ShowPauseMenu();
            }
        }
    }
}