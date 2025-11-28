using _Scripts.Core.GameState;
using _Scripts.Core.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.UI.Menus
{
    /// <summary>
    /// Menu de pause du jeu.
    /// Gere la pause, les options et le retour au menu.
    /// </summary>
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

        // Proprietes publiques
        public bool IsPaused => isPaused;

        private void Awake()
        {
            SetupButtons();
            HidePauseMenu();
        }

        private void Start()
        {
            // Cache le panel d'options au demarrage
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(false);
            }
        }

        /// <summary>
        /// Configure les listeners des boutons
        /// </summary>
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
            // Toggle pause avec ESC ou Start
            // L'input est gere par PlayerInputHandler, on ecoute juste l'etat du jeu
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

        /// <summary>
        /// Affiche le menu pause
        /// </summary>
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

        /// <summary>
        /// Cache le menu pause
        /// </summary>
        public void HidePauseMenu()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }

            // Cache aussi le panel d'options
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(false);
            }

            isPaused = false;
            Time.timeScale = 1f;

            Debug.Log("Jeu repris");
        }

        /// <summary>
        /// Reprend le jeu
        /// </summary>
        public void Resume()
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.ResumeGame();
            }

            HidePauseMenu();
        }

        /// <summary>
        /// Ouvre le menu des options
        /// </summary>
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

        /// <summary>
        /// Ferme le menu des options
        /// </summary>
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

        /// <summary>
        /// Retourne au Hub
        /// </summary>
        public void ReturnToHub()
        {
            Time.timeScale = 1f;

            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneName.Hub_Midgard_Skined, GameStateType.Hub);
            }

            Debug.Log("Retour au Hub");
        }

        /// <summary>
        /// Retourne au menu principal
        /// </summary>
        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;

            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneName.MainMenu, GameStateType.MainMenu);
            }

            Debug.Log("Retour au menu principal");
        }

        /// <summary>
        /// Quitte le jeu
        /// </summary>
        public void QuitGame()
        {
            Debug.Log("Fermeture du jeu");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// Toggle le menu pause
        /// </summary>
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