using UnityEngine;
using Loki.Player.Stats;
using Loki.Progression.Currency;

namespace Loki.UI.HUD
{
    public class HUDManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Afficheur de vie")]
        private HealthDisplay healthDisplay;

        [SerializeField]
        [Tooltip("Afficheur d'or")]
        private GoldDisplay goldDisplay;

        [SerializeField]
        [Tooltip("Afficheur de stats")]
        private StatsDisplay statsDisplay;

        [Header("Player Data")]
        [SerializeField]
        [Tooltip("ScriptableObject des stats du joueur")]
        private PlayerStatsData playerStats;

        private void Start()
        {
            InitializeHUD();
            SubscribeToEvents();
            UpdateAllDisplays();
        }
        
        private void InitializeHUD()
        {
            if (healthDisplay == null)
            {
                healthDisplay = GetComponentInChildren<HealthDisplay>();
            }

            if (goldDisplay == null)
            {
                goldDisplay = GetComponentInChildren<GoldDisplay>();
            }

            if (statsDisplay == null)
            {
                statsDisplay = GetComponentInChildren<StatsDisplay>();
            }

            Debug.Log("HUD initialise");
        }
        
        private void SubscribeToEvents()
        {
            if (playerStats != null)
            {
                playerStats.OnHealthChanged += OnHealthChanged;
                playerStats.OnStatChanged += OnStatChanged;
            }
        }
        
        private void OnDestroy()
        {
            if (playerStats != null)
            {
                playerStats.OnHealthChanged -= OnHealthChanged;
                playerStats.OnStatChanged -= OnStatChanged;
            }
        }
        
        private void UpdateAllDisplays()
        {
            UpdateHealthDisplay();
            UpdateGoldDisplay();
            UpdateStatsDisplay();
        }
        
        private void UpdateHealthDisplay()
        {
            if (healthDisplay != null && playerStats != null)
            {
                healthDisplay.UpdateHealth(playerStats.CurrentHealth, playerStats.MaxHealth);
            }
        }

        private void UpdateGoldDisplay()
        {
            if (goldDisplay != null && GoldManager.Instance != null)
            {
                goldDisplay.UpdateGold(GoldManager.Instance.CurrentGold);
            }
        }
        
        private void UpdateStatsDisplay()
        {
            if (statsDisplay != null && playerStats != null)
            {
                statsDisplay.UpdateStats(playerStats);
            }
        }

        #region Event Callbacks
        
        private void OnHealthChanged(float oldHealth, float newHealth)
        {
            UpdateHealthDisplay();
        }
        
        private void OnStatChanged(StatType statType, float amount)
        {
            UpdateStatsDisplay();
        }

        #endregion
        
        public void SetHUDVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }
        
        public void SetElementVisible(string elementName, bool visible)
        {
            Transform element = transform.Find(elementName);
            if (element != null)
            {
                element.gameObject.SetActive(visible);
            }
        }

        private void Update()
        {
            if (goldDisplay != null && GoldManager.Instance != null)
            {
                goldDisplay.UpdateGold(GoldManager.Instance.CurrentGold);
            }
        }
    }
}