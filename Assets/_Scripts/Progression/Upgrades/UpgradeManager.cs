using System.Collections.Generic;
using _Scripts.Core.Events;
using _Scripts.Player.Stats;
using _Scripts.Progression.Currency;
using UnityEngine;

namespace _Scripts.Progression.Upgrades
{
    public class UpgradeManager : MonoBehaviour
    {
        public static UpgradeManager Instance { get; private set; }

        [Header("References")]
        [SerializeField]
        [Tooltip("ScriptableObject des stats du joueur")]
        private PlayerStatsData playerStats;

        [Header("Events")]
        [SerializeField]
        [Tooltip("Déclenche quand une stat est améliorée")]
        private GameEvent onStatUpgraded;

        private Dictionary<StatType, int> upgradeLevels;
        public Dictionary<StatType, int> UpgradeLevels => upgradeLevels;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            AutoAssignPlayerStats();

            InitializeUpgradeLevels();
        }

        private void AutoAssignPlayerStats()
        {
            if (playerStats != null)
                return;
            
            playerStats = Resources.Load<PlayerStatsData>("PlayerStats");

            if (playerStats == null)
            {
                Debug.LogError(
                    " PlayerStatsData non assigné et non trouvé dans Resources.\n" +
                    "Crée un dossier :  Assets/_ScriptableObjects/Stats/Resources\n" +
                    "Et place ton PlayerStats.asset dedans."
                );
            }
            else
            {
                Debug.Log("✔ PlayerStatsData chargé automatiquement depuis Resources.");
            }
        }

        private void InitializeUpgradeLevels()
        {
            upgradeLevels = new Dictionary<StatType, int>
            {
                { StatType.PhysicalAttack, 0 },
                { StatType.MagicalAttack, 0 },
                { StatType.Defense, 0 },
                { StatType.Luck, 0 },
                { StatType.MaxHealth, 0 }
            };
        }

        public bool PurchaseUpgrade(UpgradeData upgradeData)
        {
            if (upgradeData == null)
            {
                Debug.LogError("UpgradeData null");
                return false;
            }

            if (playerStats == null)
            {
                Debug.LogError("PlayerStats non assigné dans UpgradeManager");
                return false;
            }

            int currentLevel = GetUpgradeLevel(upgradeData.StatType);
            int cost = upgradeData.CalculateCost(currentLevel);

            if (GoldManager.Instance == null || !GoldManager.Instance.HasEnoughGold(cost))
            {
                Debug.LogWarning($"Or insuffisant pour {upgradeData.UpgradeName}. Coût: {cost}");
                return false;
            }

            if (!GoldManager.Instance.RemoveGold(cost))
                return false;

            ApplyUpgrade(upgradeData);

            upgradeLevels[upgradeData.StatType]++;

            Debug.Log($"{upgradeData.UpgradeName} acheté pour {cost} or (niveau {upgradeLevels[upgradeData.StatType]})");

            onStatUpgraded?.Raise();

            return true;
        }

        private void ApplyUpgrade(UpgradeData upgradeData)
        {
            playerStats.IncreaseStat(upgradeData.StatType, upgradeData.IncreaseAmount);
        }

        public int GetUpgradeLevel(StatType statType)
        {
            if (upgradeLevels.ContainsKey(statType))
            {
                return upgradeLevels[statType];
            }
            return 0;
        }

        public int GetNextUpgradeCost(UpgradeData upgradeData)
        {
            int currentLevel = GetUpgradeLevel(upgradeData.StatType);
            return upgradeData.CalculateCost(currentLevel);
        }

        public bool CanAffordUpgrade(UpgradeData upgradeData)
        {
            int cost = GetNextUpgradeCost(upgradeData);
            return GoldManager.Instance != null && GoldManager.Instance.HasEnoughGold(cost);
        }

        public void SetUpgradeLevel(StatType statType, int level)
        {
            if (upgradeLevels.ContainsKey(statType))
            {
                upgradeLevels[statType] = Mathf.Max(0, level);
            }
        }

        public void ResetAllUpgrades()
        {
            InitializeUpgradeLevels();
            Debug.Log("Tous les niveaux d'upgrades ont été réinitialisés");
        }

        public int GetTotalUpgradesPurchased()
        {
            int total = 0;
            foreach (int level in upgradeLevels.Values)
                total += level;

            return total;
        }

        public string GetUpgradeSummary()
        {
            string summary = "Améliorations:\n";
            foreach (var kvp in upgradeLevels)
                summary += $"{kvp.Key}: Niveau {kvp.Value}\n";

            return summary;
        }
    }
}
