using _Scripts.Player.Stats;
using _Scripts.Progression.Currency;
using _Scripts.Progression.NightCycle;
using UnityEngine;

namespace _Scripts.UI.HUD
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

        [SerializeField]
        [Tooltip("Afficheur de vague")]
        private WaveDisplay waveDisplay;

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

            if (waveDisplay == null)
            {
                waveDisplay = GetComponentInChildren<WaveDisplay>();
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
            
            if (NightCycleManager.Instance != null)
            {
                NightCycleManager.Instance.OnNightChanged += OnWaveChanged;
            }
        }
        
        private void OnDestroy()
        {
            if (playerStats != null)
            {
                playerStats.OnHealthChanged -= OnHealthChanged;
                playerStats.OnStatChanged -= OnStatChanged;
            }
            
            if (NightCycleManager.Instance != null)
            {
                NightCycleManager.Instance.OnNightChanged -= OnWaveChanged;
            }
        }
        
        private void UpdateAllDisplays()
        {
            UpdateHealthDisplay();
            UpdateGoldDisplay();
            UpdateStatsDisplay();
            UpdateWaveDisplay();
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

        private void UpdateWaveDisplay()
        {
            if (waveDisplay != null && NightCycleManager.Instance != null)
            {
                waveDisplay.UpdateWave(NightCycleManager.Instance.CurrentNight);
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

        private void OnWaveChanged(int newWave)
        {
            UpdateWaveDisplay();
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
            // Met a jour l'or en temps reel
            if (goldDisplay != null && GoldManager.Instance != null)
            {
                goldDisplay.UpdateGold(GoldManager.Instance.CurrentGold);
            }
        }
    }
}