using System.Collections.Generic;
using _Scripts.Player.Stats;
using UnityEngine;

namespace _Scripts.Progression.Upgrades
{
    [CreateAssetMenu(fileName = "UpgradeDataCollection", menuName = "Loki/Progression/Upgrade Data Collection")]
    public class UpgradeDataCollection : ScriptableObject
    {
        [Header("Upgrade Data")]
        [SerializeField]
        [Tooltip("UpgradeData pour l'attaque physique")]
        private UpgradeData physicalAttackUpgrade;

        [SerializeField]
        [Tooltip("UpgradeData pour l'attaque magique")]
        private UpgradeData magicalAttackUpgrade;

        [SerializeField]
        [Tooltip("UpgradeData pour la defense")]
        private UpgradeData defenseUpgrade;

        [SerializeField]
        [Tooltip("UpgradeData pour la chance")]
        private UpgradeData luckUpgrade;

        [SerializeField]
        [Tooltip("UpgradeData pour les PV max")]
        private UpgradeData maxHealthUpgrade;
        
        public UpgradeData GetUpgradeData(StatType statType)
        {
            return statType switch
            {
                StatType.PhysicalAttack => physicalAttackUpgrade,
                StatType.MagicalAttack => magicalAttackUpgrade,
                StatType.Defense => defenseUpgrade,
                StatType.Luck => luckUpgrade,
                StatType.MaxHealth => maxHealthUpgrade,
                _ => null
            };
        }
        
        public Dictionary<StatType, UpgradeData> GetAllUpgradeData()
        {
            return new Dictionary<StatType, UpgradeData>
            {
                { StatType.PhysicalAttack, physicalAttackUpgrade },
                { StatType.MagicalAttack, magicalAttackUpgrade },
                { StatType.Defense, defenseUpgrade },
                { StatType.Luck, luckUpgrade },
                { StatType.MaxHealth, maxHealthUpgrade }
            };
        }
        
        public bool AreAllUpgradesAssigned()
        {
            return physicalAttackUpgrade != null &&
                   magicalAttackUpgrade != null &&
                   defenseUpgrade != null &&
                   luckUpgrade != null &&
                   maxHealthUpgrade != null;
        }

        public string GetSummary()
        {
            string summary = "Upgrade Data Collection :\n";
            summary += $"PhysicalAttack : {(physicalAttackUpgrade != null ? physicalAttackUpgrade.UpgradeName : "Non assigne")}\n";
            summary += $"MagicalAttack : {(magicalAttackUpgrade != null ? magicalAttackUpgrade.UpgradeName : "Non assigne")}\n";
            summary += $"Defense : {(defenseUpgrade != null ? defenseUpgrade.UpgradeName : "Non assigne")}\n";
            summary += $"Luck : {(luckUpgrade != null ? luckUpgrade.UpgradeName : "Non assigne")}\n";
            summary += $"MaxHealth : {(maxHealthUpgrade != null ? maxHealthUpgrade.UpgradeName : "Non assigne")}\n";
            return summary;
        }

        private void OnValidate()
        {
            ValidateUpgradeData(physicalAttackUpgrade, StatType.PhysicalAttack, "Physical Attack");
            ValidateUpgradeData(magicalAttackUpgrade, StatType.MagicalAttack, "Magical Attack");
            ValidateUpgradeData(defenseUpgrade, StatType.Defense, "Defense");
            ValidateUpgradeData(luckUpgrade, StatType.Luck, "Luck");
            ValidateUpgradeData(maxHealthUpgrade, StatType.MaxHealth, "Max Health");
        }

        private void ValidateUpgradeData(UpgradeData upgradeData, StatType expectedType, string fieldName)
        {
            if (upgradeData != null && upgradeData.StatType != expectedType)
            {
                Debug.LogWarning($"UpgradeDataCollection : {fieldName} a un mauvais StatType " +
                                 $"(attendu : {expectedType}, trouve : {upgradeData.StatType})");
            }
        }
    }
}