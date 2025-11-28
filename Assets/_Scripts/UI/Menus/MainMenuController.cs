using _Scripts.Core.GameState;
using _Scripts.Core.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.UI.Menus
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField]
        private GameObject mainPanel;

        [SerializeField]
        private GameObject saveSelectionPanel;

        [SerializeField]
        private GameObject optionsPanel;

        [Header("Main Buttons")]
        [SerializeField]
        private Button playButton;

        [SerializeField]
        private Button optionsButton;

        [SerializeField]
        private Button quitButton;

        [Header("Settings")]
        [SerializeField]
        private bool verboseLogging = false;

        private void Awake()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayButtonClicked);
            }
            else
            {
                Debug.LogError("PlayButton non assigne dans MainMenuController");
            }

            if (optionsButton != null)
            {
                optionsButton.onClick.AddListener(OnOptionsButtonClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitButtonClicked);
            }
            else
            {
                Debug.LogError("QuitButton non assigne dans MainMenuController");
            }
        }

        private void Start()
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.ChangeState(GameStateType.MainMenu);
            }

            ShowMainPanel();
        }
        
        private void ShowMainPanel()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (saveSelectionPanel != null) saveSelectionPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(false);
        }
        
        public void OnPlayButtonClicked()
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneName.SaveSlotMenu, GameStateType.MainMenu);
            }
            else
            {
                Debug.LogError("SceneLoader.Instance est null");
            }
        }
        
        public void OnOptionsButtonClicked()
        {
            if (mainPanel != null) mainPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(true);
        }
        
        public void BackFromOptions()
        {
            ShowMainPanel();
        }
        
        public void OnQuitButtonClicked()
        {
            Log("Bouton QUITTER clique, Fermeture de l'application");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Log(string message)
        {
            if (verboseLogging)
            {
                Debug.Log($"[MainMenu] {message}");
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(OnPlayButtonClicked);
            }

            if (optionsButton != null)
            {
                optionsButton.onClick.RemoveListener(OnOptionsButtonClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(OnQuitButtonClicked);
            }
        }
    }
}