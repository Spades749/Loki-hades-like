using System;
using System.Collections.Generic;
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
        
        public PlayerStatsSnapshot playerBaseStats;
        
        public int gold;
        public UpgradeLevelsData upgradeLevels;
        
        public SaveData(int slot)
        {
            slotIndex = slot;
            isUsed = true;
            lastSaveTime = System.DateTime.Now.ToString("o");
            currentNight = 1;
            totalPlayTime = 0f;
            gold = 0;
            
            playerBaseStats = new PlayerStatsSnapshot
            {
                physicalAttack = 10f,
                magicalAttack = 10f,
                defense = 10f,
                luck = 10f,
                maxHealth = 100f,
                currentHealth = 100f
            };
            
            upgradeLevels = new UpgradeLevelsData();
        }
        
        public SaveData()
        {
            isUsed = false;
            lastSaveTime = System.DateTime.Now.ToString("o");
            upgradeLevels = new UpgradeLevelsData();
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

        public int GetTotalUpgradesPurchased()
        {
            return upgradeLevels.GetTotalLevels();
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
            int totalUpgrades = GetTotalUpgradesPurchased();
            
            return $"Nuit {currentNight} - {timeFormatted}\n" +
                   $"Or: {gold} | Ameliorations: {totalUpgrades}\n" +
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
    public class UpgradeLevelsData
    {
        public int physicalAttackLevel;
        public int magicalAttackLevel;
        public int defenseLevel;
        public int luckLevel;
        public int maxHealthLevel;

        public UpgradeLevelsData()
        {
            physicalAttackLevel = 0;
            magicalAttackLevel = 0;
            defenseLevel = 0;
            luckLevel = 0;
            maxHealthLevel = 0;
        }

        public int GetLevel(StatType statType)
        {
            return statType switch
            {
                StatType.PhysicalAttack => physicalAttackLevel,
                StatType.MagicalAttack => magicalAttackLevel,
                StatType.Defense => defenseLevel,
                StatType.Luck => luckLevel,
                StatType.MaxHealth => maxHealthLevel,
                _ => 0
            };
        }

        public void SetLevel(StatType statType, int level)
        {
            switch (statType)
            {
                case StatType.PhysicalAttack:
                    physicalAttackLevel = level;
                    break;
                case StatType.MagicalAttack:
                    magicalAttackLevel = level;
                    break;
                case StatType.Defense:
                    defenseLevel = level;
                    break;
                case StatType.Luck:
                    luckLevel = level;
                    break;
                case StatType.MaxHealth:
                    maxHealthLevel = level;
                    break;
            }
        }

        public int GetTotalLevels()
        {
            return physicalAttackLevel + magicalAttackLevel + defenseLevel + luckLevel + maxHealthLevel;
        }

        public Dictionary<StatType, int> ToDictionary()
        {
            return new Dictionary<StatType, int>
            {
                { StatType.PhysicalAttack, physicalAttackLevel },
                { StatType.MagicalAttack, magicalAttackLevel },
                { StatType.Defense, defenseLevel },
                { StatType.Luck, luckLevel },
                { StatType.MaxHealth, maxHealthLevel }
            };
        }

        public void FromDictionary(Dictionary<StatType, int> dict)
        {
            if (dict == null) return;

            foreach (var kvp in dict)
            {
                SetLevel(kvp.Key, kvp.Value);
            }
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
        public int totalUpgrades;
        public System.DateTime lastSaveTime;

        public SaveSlotInfo(SaveData saveData)
        {
            slotIndex = saveData.slotIndex;
            isUsed = saveData.isUsed;
            currentNight = saveData.currentNight;
            totalPlayTime = saveData.totalPlayTime;
            gold = saveData.gold;
            totalUpgrades = saveData.GetTotalUpgradesPurchased();
            lastSaveTime = saveData.GetLastSaveDateTime();
        }
    }
}