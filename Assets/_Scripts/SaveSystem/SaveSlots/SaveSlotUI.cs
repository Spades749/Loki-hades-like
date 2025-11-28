using _Scripts.SaveSystem.SaveData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.SaveSystem.SaveSlots
{
    public class SaveSlotUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        [Tooltip("Bouton principal du slot")]
        private Button slotButton;

        [SerializeField]
        [Tooltip("Texte affichant le numero du slot")]
        private TextMeshProUGUI slotNumberText;

        [SerializeField]
        [Tooltip("Texte affichant les infos de la sauvegarde")]
        private TextMeshProUGUI slotInfoText;

        [SerializeField]
        [Tooltip("Bouton pour supprimer la sauvegarde")]
        private Button deleteButton;

        [Header("Visual States")]
        [SerializeField]
        [Tooltip("Image de fond du slot vide")]
        private GameObject emptySlotVisual;

        [SerializeField]
        [Tooltip("Image de fond du slot utilise")]
        private GameObject usedSlotVisual;

        private int slotIndex;
        private SaveSlotInfo slotInfo;
        private System.Action<int> onSlotSelected;
        private System.Action<int> onSlotDeleted;

        private void Awake()
        {
            if (slotButton != null)
            {
                slotButton.onClick.AddListener(OnSlotClicked);
            }

            if (deleteButton != null)
            {
                deleteButton.onClick.AddListener(OnDeleteClicked);
            }
        }
        
        public void Initialize(int index, SaveSlotInfo info, System.Action<int> selectCallback, System.Action<int> deleteCallback)
        {
            slotIndex = index;
            slotInfo = info;
            onSlotSelected = selectCallback;
            onSlotDeleted = deleteCallback;

            UpdateUI();
        }

        private void UpdateUI()
        {
            if (slotNumberText != null)
            {
                slotNumberText.text = $"Slot {slotIndex + 1}";
            }

            bool isUsed = slotInfo != null && slotInfo.isUsed;

            if (emptySlotVisual != null)
            {
                emptySlotVisual.SetActive(!isUsed);
            }

            if (usedSlotVisual != null)
            {
                usedSlotVisual.SetActive(isUsed);
            }

            if (deleteButton != null)
            {
                deleteButton.gameObject.SetActive(isUsed);
            }

            if (slotInfoText != null)
            {
                if (isUsed)
                {
                    System.TimeSpan playTime = System.TimeSpan.FromSeconds(slotInfo.totalPlayTime);
                    string timeFormatted = $"{playTime.Hours:D2}h {playTime.Minutes:D2}m";

                    slotInfoText.text = $"Nuit {slotInfo.currentNight}\n" +
                                       $"{timeFormatted}\n" +
                                       $"Or : {slotInfo.gold} | Upgrades : {slotInfo.totalUpgrades}\n" +
                                       $"{slotInfo.lastSaveTime:dd/MM/yyyy HH:mm}";
                }
                else
                {
                    slotInfoText.text = "Slot vide\n\nNouvelle partie";
                }
            }
        }

        private void OnSlotClicked()
        {
            onSlotSelected?.Invoke(slotIndex);
        }

        private void OnDeleteClicked()
        {
            onSlotDeleted?.Invoke(slotIndex);
        }

        private void OnDestroy()
        {
            if (slotButton != null)
            {
                slotButton.onClick.RemoveListener(OnSlotClicked);
            }

            if (deleteButton != null)
            {
                deleteButton.onClick.RemoveListener(OnDeleteClicked);
            }
        }
    }
}