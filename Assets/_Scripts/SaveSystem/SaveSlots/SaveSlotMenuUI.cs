using _Scripts.Core.SceneManagement;
using _Scripts.SaveSystem.SaveData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.SaveSystem.SaveSlots
{
    public class SaveSlotMenuUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        private GameObject saveSlotPrefab;

        [SerializeField]
        private Transform slotsContainer;

        [SerializeField]
        private GameObject deleteConfirmationPanel;

        [SerializeField]
        private TextMeshProUGUI deleteConfirmationText;

        [SerializeField]
        private Button confirmDeleteButton;

        [SerializeField]
        private Button cancelDeleteButton;

        [SerializeField]
        private Button backButton;

        [Header("Settings")]
        [SerializeField]
        private SceneName sceneToLoadAfterSelection = SceneName.Hub_Midgard_Skined;

        private SaveSlotUI[] slotUIs = new SaveSlotUI[5];
        private int slotToDelete = -1;

        private void Awake()
        {
            if (confirmDeleteButton != null)
            {
                confirmDeleteButton.onClick.AddListener(ConfirmDelete);
            }

            if (cancelDeleteButton != null)
            {
                cancelDeleteButton.onClick.AddListener(CancelDelete);
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackClicked);
            }

            if (deleteConfirmationPanel != null)
            {
                deleteConfirmationPanel.SetActive(false);
            }
        }

        private void Start()
        {
            RefreshSlots();
        }
        
        public void RefreshSlots()
        {
            if (SaveManager.SaveManager.Instance == null)
            {
                Debug.LogError("SaveManager non initialise");
                return;
            }

            ClearSlots();

            SaveSlotInfo[] allSlots = SaveManager.SaveManager.Instance.GetAllSlots();

            for (int i = 0; i < allSlots.Length; i++)
            {
                CreateSlotUI(i, allSlots[i]);
            }
        }

        private void ClearSlots()
        {
            foreach (Transform child in slotsContainer)
            {
                Destroy(child.gameObject);
            }

            slotUIs = new SaveSlotUI[5];
        }

        private void CreateSlotUI(int index, SaveSlotInfo slotInfo)
        {
            if (saveSlotPrefab == null || slotsContainer == null)
            {
                Debug.LogError("SaveSlotPrefab ou SlotsContainer non assigne");
                return;
            }

            GameObject slotObj = Instantiate(saveSlotPrefab, slotsContainer);
            SaveSlotUI slotUI = slotObj.GetComponent<SaveSlotUI>();

            if (slotUI != null)
            {
                slotUI.Initialize(index, slotInfo, OnSlotSelected, OnSlotDeleteRequested);
                slotUIs[index] = slotUI;
            }
            else
            {
                Debug.LogError("SaveSlotUI component manquant sur le prefab");
            }
        }

        private void OnSlotSelected(int slotIndex)
        {
            if (SaveManager.SaveManager.Instance == null)
            {
                Debug.LogError("SaveManager non initialise");
                return;
            }

            bool hasExistingSave = SaveManager.SaveManager.Instance.HasSaveInSlot(slotIndex);

            if (hasExistingSave)
            {
                LoadGame(slotIndex);
            }
            else
            {
                CreateNewGame(slotIndex);
            }
        }

        private void LoadGame(int slotIndex)
        {
            if (SaveManager.SaveManager.Instance.LoadGame(slotIndex))
            {
                LoadGameScene();
            }
            else
            {
                Debug.LogError($"Echec du chargement du slot {slotIndex}");
            }
        }

        private void CreateNewGame(int slotIndex)
        {
            SaveManager.SaveManager.Instance.NewGame(slotIndex);
            LoadGameScene();
        }

        private void LoadGameScene()
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(sceneToLoadAfterSelection, Core.GameState.GameStateType.Hub);
            }
            else
            {
                Debug.LogError("SceneLoader non initialise");
            }
        }

        private void OnSlotDeleteRequested(int slotIndex)
        {
            slotToDelete = slotIndex;

            if (deleteConfirmationPanel != null)
            {
                deleteConfirmationPanel.SetActive(true);
            }

            if (deleteConfirmationText != null)
            {
                deleteConfirmationText.text = $"Supprimer la sauvegarde du Slot {slotIndex + 1} ?\n\nCette action est irreversible.";
            }
        }

        private void ConfirmDelete()
        {
            if (slotToDelete >= 0 && SaveManager.SaveManager.Instance != null)
            {
                SaveManager.SaveManager.Instance.DeleteSave(slotToDelete);
                slotToDelete = -1;

                if (deleteConfirmationPanel != null)
                {
                    deleteConfirmationPanel.SetActive(false);
                }

                RefreshSlots();
            }
        }

        private void CancelDelete()
        {
            slotToDelete = -1;

            if (deleteConfirmationPanel != null)
            {
                deleteConfirmationPanel.SetActive(false);
            }
        }

        private void OnBackClicked()
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneName.MainMenu, Core.GameState.GameStateType.MainMenu);
            }
        }

        private void OnDestroy()
        {
            if (confirmDeleteButton != null)
            {
                confirmDeleteButton.onClick.RemoveListener(ConfirmDelete);
            }

            if (cancelDeleteButton != null)
            {
                cancelDeleteButton.onClick.RemoveListener(CancelDelete);
            }

            if (backButton != null)
            {
                backButton.onClick.RemoveListener(OnBackClicked);
            }
        }
    }
}