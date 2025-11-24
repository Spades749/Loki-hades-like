using System;
using UnityEngine;
using Loki.Player.Stats;

namespace Loki.SaveSystem.SaveData
{
    [System.Serializable]
    public class SaveData
    {
        public int slotIndex;
        public string lastSaveTime;
        public bool isUsed;
        
        public int currentNight;
        public float totalPlayTime;
        
        public PlayerStatsSnapshot playerStats;
        
        public int gold;
        
        public SaveData(int slot)
        {
            slotIndex = slot;
            isUsed = true;
            lastSaveTime = System.DateTime.Now.ToString("o"); // Format ISO 8601
            currentNight = 1;
            totalPlayTime = 0f;
            gold = 0;
            
            playerStats = new PlayerStatsSnapshot
            {
                physicalAttack = 10f,
                magicalAttack = 10f,
                defense = 10f,
                luck = 10f,
                maxHealth = 100f,
                currentHealth = 100f
            };
        }
        
        public SaveData()
        {
            isUsed = false;
            lastSaveTime = System.DateTime.Now.ToString("o");
        }
        
        public System.DateTime GetLastSaveDateTime()
        {
            try
            {
                return System.DateTime.Parse(lastSaveTime);
            }
            catch
            {
                return System.DateTime.MinValue;
            }
        }
        
        public void UpdatePlayTime(float deltaTime)
        {
            totalPlayTime += deltaTime;
        }
        
        public void IncrementNight()
        {
            currentNight++;
            Debug.Log($"Nuit {currentNight} commencee");
        }

        public void AddGold(int amount)
        {
            gold += amount;
            gold = Mathf.Max(0, gold);
        }
        
        public bool RemoveGold(int amount)
        {
            if (gold >= amount)
            {
                gold -= amount;
                return true;
            }
            return false;
        }
        
        public string GetSaveDescription()
        {
            if (!isUsed)
            {
                return "Slot vide";
            }

            System.TimeSpan playTime = System.TimeSpan.FromSeconds(totalPlayTime);
            string timeFormatted = $"{playTime.Hours:D2}:{playTime.Minutes:D2}:{playTime.Seconds:D2}";

            System.DateTime saveDate = GetLastSaveDateTime();
            
            return $"Nuit {currentNight} - {timeFormatted}\n" +
                   $"Or: {gold}\n" +
                   $"Derniere sauvegarde: {saveDate:dd/MM/yyyy HH:mm}";
        }
        
        public string ToJson()
        {
            return JsonUtility.ToJson(this, true);
        }
        
        public static SaveData FromJson(string json)
        {
            try
            {
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Erreur lors de la deserialisation: {e.Message}");
                return null;
            }
        }
        
        public SaveData Clone()
        {
            string json = ToJson();
            return FromJson(json);
        }
    }
    
    [System.Serializable]
    public class SaveSlotInfo
    {
        public int slotIndex;
        public bool isUsed;
        public int currentNight;
        public float totalPlayTime;
        public int gold;
        public System.DateTime lastSaveTime;

        public SaveSlotInfo(SaveData saveData)
        {
            slotIndex = saveData.slotIndex;
            isUsed = saveData.isUsed;
            currentNight = saveData.currentNight;
            totalPlayTime = saveData.totalPlayTime;
            gold = saveData.gold;
            lastSaveTime = saveData.GetLastSaveDateTime();
        }
    }
}