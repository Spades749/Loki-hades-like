using UnityEngine;
using UnityEngine.UI;
using Loki.Core.SceneManagement;
using Loki.Core.GameState;
using Loki.SaveSystem.SaveManager;

namespace Loki.UI.Menus
{
    /// <summary>
    /// Controleur du menu principal.
    /// Gere la selection de slot de sauvegarde et la navigation.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField]
        [Tooltip("Panel principal avec les boutons")]
        private GameObject mainPanel;

        [SerializeField]
        [Tooltip("Panel de selection de sauvegarde")]
        private GameObject saveSelectionPanel;

        [SerializeField]
        [Tooltip("Panel des options")]
        private GameObject optionsPanel;

        [Header("Main Buttons")]
        [SerializeField]
        private Button newGameButton;

        [SerializeField]
        private Button continueButton;

        [SerializeField]
        private Button optionsButton;

        [SerializeField]
        private Button quitButton;

        [Header("Save Slot Buttons")]
        [SerializeField]
        [Tooltip("Boutons de slots de sauvegarde (5)")]
        private Button[] saveSlotButtons = new Button[5];

        private void Awake()
        {
            SetupButtons();
        }

        private void Start()
        {
            ShowMainPanel();
            UpdateContinueButton();
        }

        /// <summary>
        /// Configure les listeners des boutons
        /// </summary>
        private void SetupButtons()
        {
            if (newGameButton != null)
            {
                newGameButton.onClick.AddListener(OnNewGameClicked);
            }

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClicked);
            }

            if (optionsButton != null)
            {
                optionsButton.onClick.AddListener(OnOptionsClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClicked);
            }

            // Setup des boutons de slots
            for (int i = 0; i < saveSlotButtons.Length; i++)
            {
                int slotIndex = i; // Capture pour la closure
                if (saveSlotButtons[i] != null)
                {
                    saveSlotButtons[i].onClick.AddListener(() => OnSaveSlotClicked(slotIndex));
                }
            }
        }

        /// <summary>
        /// Affiche le panel principal
        /// </summary>
        private void ShowMainPanel()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (saveSelectionPanel != null) saveSelectionPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(false);
        }

        /// <summary>
        /// Affiche le panel de selection de sauvegarde
        /// </summary>
        private void ShowSaveSelectionPanel()
        {
            if (mainPanel != null) mainPanel.SetActive(false);
            if (saveSelectionPanel != null) saveSelectionPanel.SetActive(true);

            UpdateSaveSlots();
        }

        /// <summary>
        /// Met a jour les boutons de slots avec les infos de sauvegarde
        /// </summary>
        private void UpdateSaveSlots()
        {
            if (SaveManager.Instance == null) return;

            for (int i = 0; i < saveSlotButtons.Length; i++)
            {
                if (saveSlotButtons[i] == null) continue;

                var slotInfo = SaveManager.Instance.GetSlotInfo(i);
                var buttonText = saveSlotButtons[i].GetComponentInChildren<TMPro.TextMeshProUGUI>();

                if (buttonText != null)
                {
                    if (slotInfo.isUsed)
                    {
                        buttonText.text = $"Slot {i + 1}\nNuit {slotInfo.currentNight}\nOr: {slotInfo.gold}";
                    }
                    else
                    {
                        buttonText.text = $"Slot {i + 1}\nVide";
                    }
                }
            }
        }

        /// <summary>
        /// Active/desactive le bouton Continuer
        /// </summary>
        private void UpdateContinueButton()
        {
            if (continueButton == null || SaveManager.Instance == null) return;

            // Verifie s'il y a au moins une sauvegarde
            bool hasSave = false;
            for (int i = 0; i < 5; i++)
            {
                if (SaveManager.Instance.HasSaveInSlot(i))
                {
                    hasSave = true;
                    break;
                }
            }

            continueButton.interactable = hasSave;
        }

        #region Button Callbacks

        /// <summary>
        /// Clic sur Nouvelle Partie
        /// </summary>
        private void OnNewGameClicked()
        {
            ShowSaveSelectionPanel();
        }

        /// <summary>
        /// Clic sur Continuer
        /// </summary>
        private void OnContinueClicked()
        {
            if (SaveManager.Instance == null) return;

            // Trouve le dernier slot utilise
            int lastSlot = -1;
            System.DateTime lastSaveTime = System.DateTime.MinValue;

            for (int i = 0; i < 5; i++)
            {
                var slotInfo = SaveManager.Instance.GetSlotInfo(i);
                if (slotInfo.isUsed && slotInfo.lastSaveTime > lastSaveTime)
                {
                    lastSlot = i;
                    lastSaveTime = slotInfo.lastSaveTime;
                }
            }

            if (lastSlot >= 0)
            {
                LoadGameFromSlot(lastSlot);
            }
        }

        /// <summary>
        /// Clic sur Options
        /// </summary>
        private void OnOptionsClicked()
        {
            if (mainPanel != null) mainPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(true);
        }

        /// <summary>
        /// Clic sur Quitter
        /// </summary>
        private void OnQuitClicked()
        {
            Debug.Log("Fermeture du jeu");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// Clic sur un slot de sauvegarde
        /// </summary>
        private void OnSaveSlotClicked(int slotIndex)
        {
            if (SaveManager.Instance == null) return;

            // Si le slot est vide, creer nouvelle partie
            if (!SaveManager.Instance.HasSaveInSlot(slotIndex))
            {
                SaveManager.Instance.NewGame(slotIndex);
            }

            // Charger la partie
            LoadGameFromSlot(slotIndex);
        }

        #endregion

        /// <summary>
        /// Charge une partie depuis un slot
        /// </summary>
        private void LoadGameFromSlot(int slotIndex)
        {
            if (SaveManager.Instance == null) return;

            bool success = SaveManager.Instance.LoadGame(slotIndex);

            if (success)
            {
                Debug.Log($"Partie chargee depuis le slot {slotIndex}");

                // Charger le Hub
                if (SceneLoader.Instance != null)
                {
                    SceneLoader.Instance.LoadScene(SceneName.Hub_Midgard_Skined, GameStateType.Hub);
                }
            }
            else
            {
                Debug.LogError($"Echec du chargement du slot {slotIndex}");
            }
        }

        /// <summary>
        /// Retour depuis les options
        /// </summary>
        public void BackFromOptions()
        {
            ShowMainPanel();
        }

        /// <summary>
        /// Retour depuis la selection de sauvegarde
        /// </summary>
        public void BackFromSaveSelection()
        {
            ShowMainPanel();
        }
    }
}