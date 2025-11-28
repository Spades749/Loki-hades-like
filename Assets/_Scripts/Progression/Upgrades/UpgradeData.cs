using _Scripts.Player.Stats;
using UnityEngine;

namespace _Scripts.Progression.Upgrades
{
    [CreateAssetMenu(fileName = "NewUpgrade", menuName = "Loki/Progression/Upgrade Data")]
    public class UpgradeData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField]
        [Tooltip("Nom de l'amelioration")]
        private string upgradeName = "Nouvelle Amelioration";

        [SerializeField]
        [TextArea(2, 4)]
        [Tooltip("Description de l'amelioration")]
        private string description = "Description de l'amelioration";

        [Header("Stat")]
        [SerializeField]
        [Tooltip("Type de stat a ameliorer")]
        private StatType statType = StatType.PhysicalAttack;

        [SerializeField]
        [Tooltip("Montant d'augmentation par niveau")]
        private float increaseAmount = 1f;

        [Header("Cost")]
        [SerializeField]
        [Tooltip("Cout de base de la premiere amelioration")]
        private int baseCost = 10;

        [SerializeField]
        [Tooltip("Multiplicateur de cout par niveau (exponentiel)")]
        private float costMultiplier = 1.5f;

        [Header("Visual")]
        [SerializeField]
        [Tooltip("Icone de l'amelioration (pour l'UI)")]
        private Sprite icon;
        
        public string UpgradeName => upgradeName;
        public string Description => description;
        public StatType StatType => statType;
        public float IncreaseAmount => increaseAmount;
        public int BaseCost => baseCost;
        public float CostMultiplier => costMultiplier;
        public Sprite Icon => icon;
        
        public int CalculateCost(int currentLevel)
        {
            if (currentLevel < 0)
            {
                Debug.LogWarning("Niveau negatif pour le calcul de cout");
                return baseCost;
            }

            float cost = baseCost * Mathf.Pow(costMultiplier, currentLevel);
            return Mathf.RoundToInt(cost);
        }
        
        public string GetDescriptionWithCost(int currentLevel)
        {
            int cost = CalculateCost(currentLevel);
            return $"{description}\n\n+{increaseAmount} {GetStatDisplayName()}\nCout: {cost} or";
        }
        
        private string GetStatDisplayName()
        {
            return statType switch
            {
                StatType.PhysicalAttack => "Attaque Physique",
                StatType.MagicalAttack => "Attaque Magique",
                StatType.Defense => "Defense",
                StatType.Luck => "Chance",
                StatType.MaxHealth => "PV Max",
                _ => statType.ToString()
            };
        }

        private void OnValidate()
        {
            baseCost = Mathf.Max(1, baseCost);
            costMultiplier = Mathf.Max(1f, costMultiplier);
            increaseAmount = Mathf.Max(0.1f, increaseAmount);
        }
    }
}