using UnityEngine;
using Loki.Player.Stats;
using Loki.Core.Events;

namespace Loki.SaveSystem.SaveManager
{
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }
        
        private const int MAX_SAVE_SLOTS = 5;
        private const string SAVE_KEY_PREFIX = "Loki_SaveSlot_";

        [Header("References")]
        [SerializeField]
        [Tooltip("ScriptableObject des stats du joueur")]
        private PlayerStatsData playerStats;

        [Header("Events")]
        [SerializeField]
        [Tooltip("Declenche quand une sauvegarde est effectuee")]
        private GameEvent onGameSaved;

        [SerializeField]
        [Tooltip("Declenche quand une sauvegarde est chargee")]
        private GameEvent onGameLoaded;
        
        private SaveData.SaveData currentSaveData;
        private int currentSlotIndex = -1;
        private float playTimeThisSession = 0f;
        
        public SaveData.SaveData CurrentSaveData => currentSaveData;
        public int CurrentSlotIndex => currentSlotIndex;
        public bool HasActiveSave => currentSaveData != null && currentSlotIndex >= 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            if (HasActiveSave)
            {
                playTimeThisSession += Time.deltaTime;
            }
        }

        private void OnApplicationQuit()
        {
            if (HasActiveSave)
            {
                SaveGame();
            }
        }
        
        public bool LoadGame(int slotIndex)
        {
            if (!IsValidSlotIndex(slotIndex))
            {
                Debug.LogError($"Index de slot invalide: {slotIndex}");
                return false;
            }

            string saveKey = GetSaveKey(slotIndex);

            if (!PlayerPrefs.HasKey(saveKey))
            {
                Debug.LogWarning($"Aucune sauvegarde trouvee dans le slot {slotIndex}");
                return false;
            }

            string json = PlayerPrefs.GetString(saveKey);
            SaveData.SaveData loadedData = SaveData.SaveData.FromJson(json);

            if (loadedData == null)
            {
                Debug.LogError($"Erreur lors du chargement du slot {slotIndex}");
                return false;
            }

            currentSaveData = loadedData;
            currentSlotIndex = slotIndex;
            playTimeThisSession = 0f;

            ApplySaveDataToGame();

            Debug.Log($"Sauvegarde chargee depuis le slot {slotIndex}");
            onGameLoaded?.Raise();

            return true;
        }
        
        public void SaveGame()
        {
            if (!HasActiveSave)
            {
                Debug.LogError("Aucune sauvegarde active a sauvegarder");
                return;
            }

            UpdateSaveDataFromGame();

            string json = currentSaveData.ToJson();
            string saveKey = GetSaveKey(currentSlotIndex);

            PlayerPrefs.SetString(saveKey, json);
            PlayerPrefs.Save();

            Debug.Log($"Jeu sauvegarde dans le slot {currentSlotIndex}");
            onGameSaved?.Raise();
        }
        
        public void NewGame(int slotIndex)
        {
            if (!IsValidSlotIndex(slotIndex))
            {
                Debug.LogError($"Index de slot invalide: {slotIndex}");
                return;
            }

            currentSaveData = new SaveData.SaveData(slotIndex);
            currentSlotIndex = slotIndex;
            playTimeThisSession = 0f;
            
            if (playerStats != null)
            {
                playerStats.ResetToBase();
            }
            
            if (Progression.Currency.GoldManager.Instance != null)
            {
                Progression.Currency.GoldManager.Instance.SetGold(0);
            }

            if (Progression.NightCycle.NightCycleManager.Instance != null)
            {
                Progression.NightCycle.NightCycleManager.Instance.SetNight(1);
            }

            SaveGame();

            Debug.Log($"Nouvelle partie creee dans le slot {slotIndex}");
        }
        
        public void DeleteSave(int slotIndex)
        {
            if (!IsValidSlotIndex(slotIndex))
            {
                Debug.LogError($"Index de slot invalide: {slotIndex}");
                return;
            }

            string saveKey = GetSaveKey(slotIndex);
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();

            if (currentSlotIndex == slotIndex)
            {
                currentSaveData = null;
                currentSlotIndex = -1;
            }

            Debug.Log($"Sauvegarde du slot {slotIndex} supprimee");
        }
        
        public bool HasSaveInSlot(int slotIndex)
        {
            if (!IsValidSlotIndex(slotIndex))
            {
                return false;
            }

            string saveKey = GetSaveKey(slotIndex);
            return PlayerPrefs.HasKey(saveKey);
        }
        
        public SaveData.SaveSlotInfo GetSlotInfo(int slotIndex)
        {
            if (!HasSaveInSlot(slotIndex))
            {
                return null;
            }

            string saveKey = GetSaveKey(slotIndex);
            string json = PlayerPrefs.GetString(saveKey);
            SaveData.SaveData data = SaveData.SaveData.FromJson(json);

            return data != null ? new SaveData.SaveSlotInfo(data) : null;
        }
        
        public SaveData.SaveSlotInfo[] GetAllSlots()
        {
            SaveData.SaveSlotInfo[] slots = new SaveData.SaveSlotInfo[MAX_SAVE_SLOTS];

            for (int i = 0; i < MAX_SAVE_SLOTS; i++)
            {
                slots[i] = GetSlotInfo(i);
            }

            return slots;
        }
        
        public void DeleteAllSaves()
        {
            for (int i = 0; i < MAX_SAVE_SLOTS; i++)
            {
                DeleteSave(i);
            }

            Debug.Log("Toutes les sauvegardes ont ete supprimees");
        }

        #region Private Methods
        
        private void UpdateSaveDataFromGame()
        {
            if (currentSaveData == null) return;
            
            currentSaveData.UpdatePlayTime(playTimeThisSession);
            playTimeThisSession = 0f;
            currentSaveData.lastSaveTime = System.DateTime.Now.ToString("o");

            if (playerStats != null)
            {
                currentSaveData.playerStats = playerStats.GetSnapshot();
            }
            
            if (Progression.Currency.GoldManager.Instance != null)
            {
                currentSaveData.gold = Progression.Currency.GoldManager.Instance.CurrentGold;
            }
            
            if (Progression.NightCycle.NightCycleManager.Instance != null)
            {
                currentSaveData.currentNight = Progression.NightCycle.NightCycleManager.Instance.CurrentNight;
            }
        }
        
        private void ApplySaveDataToGame()
        {
            if (currentSaveData == null) return;
            
            if (playerStats != null)
            {
                playerStats.LoadSnapshot(currentSaveData.playerStats);
            }
            
            if (Progression.Currency.GoldManager.Instance != null)
            {
                Progression.Currency.GoldManager.Instance.SetGold(currentSaveData.gold);
            }
            
            if (Progression.NightCycle.NightCycleManager.Instance != null)
            {
                Progression.NightCycle.NightCycleManager.Instance.SetNight(currentSaveData.currentNight);
            }
        }
        
        private string GetSaveKey(int slotIndex)
        {
            return $"{SAVE_KEY_PREFIX}{slotIndex}";
        }
        
        private bool IsValidSlotIndex(int slotIndex)
        {
            return slotIndex >= 0 && slotIndex < MAX_SAVE_SLOTS;
        }

        #endregion
    }
}