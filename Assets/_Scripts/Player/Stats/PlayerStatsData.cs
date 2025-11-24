using System;
using UnityEngine;

namespace Loki.Player.Stats
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Loki/Stats/Player Stats")]
    public class PlayerStatsData : ScriptableObject
    {
        [Header("Base Stats (Initial Values)")]
        [SerializeField]
        [Tooltip("Attaque physique de base")]
        private float basePhysicalAttack = 10f;

        [SerializeField]
        [Tooltip("Attaque magique de base")]
        private float baseMagicalAttack = 10f;

        [SerializeField]
        [Tooltip("Defense de base")]
        private float baseDefense = 10f;

        [SerializeField]
        [Tooltip("Chance de base (bonus sur l'or)")]
        private float baseLuck = 10f;

        [SerializeField]
        [Tooltip("Points de vie maximum de base")]
        private float baseMaxHealth = 100f;

        [Header("Current Stats (Runtime Values)")]
        [SerializeField]
        private float currentPhysicalAttack;

        [SerializeField]
        private float currentMagicalAttack;

        [SerializeField]
        private float currentDefense;

        [SerializeField]
        private float currentLuck;

        [SerializeField]
        private float currentMaxHealth;

        [SerializeField]
        private float currentHealth;
        
        public float PhysicalAttack => currentPhysicalAttack;
        public float MagicalAttack => currentMagicalAttack;
        public float Defense => currentDefense;
        public float Luck => currentLuck;
        public float MaxHealth => currentMaxHealth;
        public float CurrentHealth => currentHealth;
        
        public event Action<StatType, float> OnStatChanged;
        public event Action<float, float> OnHealthChanged; // oldHealth, newHealth
        
        public void ResetToBase()
        {
            currentPhysicalAttack = basePhysicalAttack;
            currentMagicalAttack = baseMagicalAttack;
            currentDefense = baseDefense;
            currentLuck = baseLuck;
            currentMaxHealth = baseMaxHealth;
            currentHealth = baseMaxHealth;

            Debug.Log("Stats du joueur reinitialisees aux valeurs de base");
        }

        public void IncreaseStat(StatType statType, float amount)
        {
            switch (statType)
            {
                case StatType.PhysicalAttack:
                    currentPhysicalAttack += amount;
                    break;
                case StatType.MagicalAttack:
                    currentMagicalAttack += amount;
                    break;
                case StatType.Defense:
                    currentDefense += amount;
                    break;
                case StatType.Luck:
                    currentLuck += amount;
                    break;
                case StatType.MaxHealth:
                    currentMaxHealth += amount;
                    // Augmente aussi la vie actuelle proportionnellement
                    currentHealth = Mathf.Min(currentHealth + amount, currentMaxHealth);
                    break;
            }

            OnStatChanged?.Invoke(statType, amount);
            Debug.Log($"Stat {statType} augmentee de {amount}. Nouvelle valeur: {GetStatValue(statType)}");
        }

        public float GetStatValue(StatType statType)
        {
            return statType switch
            {
                StatType.PhysicalAttack => currentPhysicalAttack,
                StatType.MagicalAttack => currentMagicalAttack,
                StatType.Defense => currentDefense,
                StatType.Luck => currentLuck,
                StatType.MaxHealth => currentMaxHealth,
                _ => 0f
            };
        }

        public void ModifyHealth(float amount)
        {
            float oldHealth = currentHealth;
            currentHealth = Mathf.Clamp(currentHealth + amount, 0f, currentMaxHealth);
            
            if (!Mathf.Approximately(oldHealth, currentHealth))
            {
                OnHealthChanged?.Invoke(oldHealth, currentHealth);
            }
        }

        public void HealToFull()
        {
            ModifyHealth(currentMaxHealth);
        }

        public bool IsDead()
        {
            return currentHealth <= 0f;
        }

        public void SetHealthToOne()
        {
            float oldHealth = currentHealth;
            currentHealth = 1f;
            OnHealthChanged?.Invoke(oldHealth, currentHealth);
        }
        
        public PlayerStatsSnapshot GetSnapshot()
        {
            return new PlayerStatsSnapshot
            {
                physicalAttack = currentPhysicalAttack,
                magicalAttack = currentMagicalAttack,
                defense = currentDefense,
                luck = currentLuck,
                maxHealth = currentMaxHealth,
                currentHealth = currentHealth
            };
        }
        
        public void LoadSnapshot(PlayerStatsSnapshot snapshot)
        {
            currentPhysicalAttack = snapshot.physicalAttack;
            currentMagicalAttack = snapshot.magicalAttack;
            currentDefense = snapshot.defense;
            currentLuck = snapshot.luck;
            currentMaxHealth = snapshot.maxHealth;
            currentHealth = snapshot.currentHealth;

            Debug.Log("Stats du joueur chargees depuis la sauvegarde");
        }
    }
    
    public enum StatType
    {
        PhysicalAttack,
        MagicalAttack,
        Defense,
        Luck,
        MaxHealth
    }
    
    [Serializable]
    public struct PlayerStatsSnapshot
    {
        public float physicalAttack;
        public float magicalAttack;
        public float defense;
        public float luck;
        public float maxHealth;
        public float currentHealth;
    }
}