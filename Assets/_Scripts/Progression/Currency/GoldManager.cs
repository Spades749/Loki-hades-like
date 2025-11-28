using _Scripts.Core.Events;
using _Scripts.Player.Stats;
using UnityEngine;

namespace _Scripts.Progression.Currency
{
    public class GoldManager : MonoBehaviour
    {
        public static GoldManager Instance { get; private set; }

        [Header("References")]
        [SerializeField]
        [Tooltip("ScriptableObject des stats du joueur (pour le bonus de chance)")]
        private PlayerStatsData playerStats;

        [Header("Events")]
        [SerializeField]
        [Tooltip("Declenche quand de l'or est collecte")]
        private IntGameEvent onGoldCollected;

        [SerializeField]
        [Tooltip("Declenche quand de l'or est depense")]
        private IntGameEvent onGoldSpent;

        [SerializeField]
        [Tooltip("Declenche quand le montant total d'or change")]
        private IntGameEvent onGoldChanged;

        private int currentGold = 0;
        
        public int CurrentGold => currentGold;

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

        public void AddGold(int baseAmount)
        {
            if (baseAmount <= 0)
            {
                Debug.LogWarning("Tentative d'ajout d'or avec un montant invalide");
                return;
            }
            
            int finalAmount = ApplyLuckBonus(baseAmount);

            currentGold += finalAmount;

            Debug.Log($"Or collecte: {finalAmount} (base: {baseAmount}, bonus luck: {finalAmount - baseAmount})");
            
            onGoldCollected?.Raise(finalAmount);
            onGoldChanged?.Raise(currentGold);
        }
        
        public bool RemoveGold(int amount)
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Tentative de retrait d'or avec un montant invalide");
                return false;
            }

            if (currentGold < amount)
            {
                Debug.LogWarning($"Or insuffisant: {currentGold}/{amount}");
                return false;
            }

            currentGold -= amount;

            Debug.Log($"Or depense: {amount} (reste: {currentGold})");
            
            onGoldSpent?.Raise(amount);
            onGoldChanged?.Raise(currentGold);

            return true;
        }
        
        public bool HasEnoughGold(int amount)
        {
            return currentGold >= amount;
        }
        
        // Formule : finalGold = baseGold * (1 + luck/100)
        private int ApplyLuckBonus(int baseAmount)
        {
            if (playerStats == null)
            {
                return baseAmount;
            }

            float luckStat = playerStats.Luck;
            float bonusMultiplier = 1f + (luckStat / 100f);
            int finalAmount = Mathf.RoundToInt(baseAmount * bonusMultiplier);

            return finalAmount;
        }

        public int CalculateBonusGold(int baseAmount)
        {
            int withBonus = ApplyLuckBonus(baseAmount);
            return withBonus - baseAmount;
        }

        public void SetGold(int amount)
        {
            currentGold = Mathf.Max(0, amount);
            onGoldChanged?.Raise(currentGold);
        }
        
        public void ResetGold()
        {
            SetGold(0);
            Debug.Log("Or reinitialise");
        }
        
        public string GetGoldFormatted()
        {
            return currentGold.ToString("N0");
        }
    }
}