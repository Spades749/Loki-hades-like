using _Scripts.Player.Stats;
using _Scripts.Progression.Currency;
using _Scripts.Progression.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.UI.ShopUI
{
    public class MerchantUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Donnees des stats du joueur")]
        private PlayerStatsData playerStats;

        [Header("UI Panel")]
        [SerializeField]
        [Tooltip("Panel principal du marchand")]
        private GameObject merchantPanel;

        [Header("Upgrade Buttons")]
        [SerializeField]
        [Tooltip("Bouton upgrade Attaque Physique")]
        private Button physicalAttackButton;

        [SerializeField]
        [Tooltip("Bouton upgrade Attaque Magique")]
        private Button magicalAttackButton;

        [SerializeField]
        [Tooltip("Bouton upgrade Defense")]
        private Button defenseButton;

        [SerializeField]
        [Tooltip("Bouton upgrade Chance")]
        private Button luckButton;

        [SerializeField]
        [Tooltip("Bouton upgrade PV Max")]
        private Button maxHealthButton;

        [Header("Stat Texts")]
        [SerializeField]
        private TextMeshProUGUI physicalAttackText;

        [SerializeField]
        private TextMeshProUGUI magicalAttackText;

        [SerializeField]
        private TextMeshProUGUI defenseText;

        [SerializeField]
        private TextMeshProUGUI luckText;

        [SerializeField]
        private TextMeshProUGUI maxHealthText;

        [Header("Cost Texts")]
        [SerializeField]
        private TextMeshProUGUI physicalAttackCostText;

        [SerializeField]
        private TextMeshProUGUI magicalAttackCostText;

        [SerializeField]
        private TextMeshProUGUI defenseCostText;

        [SerializeField]
        private TextMeshProUGUI luckCostText;

        [SerializeField]
        private TextMeshProUGUI maxHealthCostText;

        [Header("Gold Display")]
        [SerializeField]
        private TextMeshProUGUI playerGoldText;

        [Header("Close Button")]
        [SerializeField]
        private Button closeButton;

        [Header("Upgrade Data")]
        [SerializeField]
        [Tooltip("Donnees d'upgrade Attaque Physique")]
        private UpgradeData physicalAttackUpgrade;

        [SerializeField]
        [Tooltip("Donnees d'upgrade Attaque Magique")]
        private UpgradeData magicalAttackUpgrade;

        [SerializeField]
        [Tooltip("Donnees d'upgrade Defense")]
        private UpgradeData defenseUpgrade;

        [SerializeField]
        [Tooltip("Donnees d'upgrade Chance")]
        private UpgradeData luckUpgrade;

        [SerializeField]
        [Tooltip("Donnees d'upgrade PV Max")]
        private UpgradeData maxHealthUpgrade;

        private void Awake()
        {
            SetupButtons();
        }

        private void OnEnable()
        {
            UpdateUI();
        }
        
        private void SetupButtons()
        {
            if (physicalAttackButton != null)
            {
                physicalAttackButton.onClick.AddListener(() => PurchaseUpgrade(physicalAttackUpgrade));
            }

            if (magicalAttackButton != null)
            {
                magicalAttackButton.onClick.AddListener(() => PurchaseUpgrade(magicalAttackUpgrade));
            }

            if (defenseButton != null)
            {
                defenseButton.onClick.AddListener(() => PurchaseUpgrade(defenseUpgrade));
            }

            if (luckButton != null)
            {
                luckButton.onClick.AddListener(() => PurchaseUpgrade(luckUpgrade));
            }

            if (maxHealthButton != null)
            {
                maxHealthButton.onClick.AddListener(() => PurchaseUpgrade(maxHealthUpgrade));
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseMerchant);
            }
        }
        
        private void UpdateUI()
        {
            UpdateStatsDisplay();
            UpdateCostsDisplay();
            UpdateButtonsInteractability();
            UpdateGoldDisplay();
        }

        private void UpdateStatsDisplay()
        {
            if (playerStats == null) return;

            if (physicalAttackText != null)
            {
                physicalAttackText.text = $"ATK Physique: {playerStats.PhysicalAttack:F0}";
            }

            if (magicalAttackText != null)
            {
                magicalAttackText.text = $"ATK Magique: {playerStats.MagicalAttack:F0}";
            }

            if (defenseText != null)
            {
                float reduction = DamageCalculator.CalculateDamageReduction(playerStats.Defense);
                defenseText.text = $"Defense: {playerStats.Defense:F0} (-{reduction * 100f:F1}%)";
            }

            if (luckText != null)
            {
                luckText.text = $"Chance: {playerStats.Luck:F0} (+{playerStats.Luck:F0}% or)";
            }

            if (maxHealthText != null)
            {
                maxHealthText.text = $"PV Max: {playerStats.MaxHealth:F0}";
            }
        }
        
        private void UpdateCostsDisplay()
        {
            if (UpgradeManager.Instance == null) return;

            UpdateCostText(physicalAttackCostText, physicalAttackUpgrade);
            UpdateCostText(magicalAttackCostText, magicalAttackUpgrade);
            UpdateCostText(defenseCostText, defenseUpgrade);
            UpdateCostText(luckCostText, luckUpgrade);
            UpdateCostText(maxHealthCostText, maxHealthUpgrade);
        }

        private void UpdateCostText(TextMeshProUGUI costText, UpgradeData upgrade)
        {
            if (costText == null || upgrade == null)
            {
                Debug.Log ("Coût ou upgrade null");
                return;
            }
            Debug.Log ("passage 1");
            int cost = UpgradeManager.Instance.GetNextUpgradeCost(upgrade);
            Debug.Log ("passage 2");
            costText.text = $"Cout: {cost} or";
        }

        private void UpdateButtonsInteractability()
        {
            if (UpgradeManager.Instance == null || GoldManager.Instance == null) return;

            UpdateButtonInteractable(physicalAttackButton, physicalAttackUpgrade);
            UpdateButtonInteractable(magicalAttackButton, magicalAttackUpgrade);
            UpdateButtonInteractable(defenseButton, defenseUpgrade);
            UpdateButtonInteractable(luckButton, luckUpgrade);
            UpdateButtonInteractable(maxHealthButton, maxHealthUpgrade);
        }
        
        private void UpdateButtonInteractable(Button button, UpgradeData upgrade)
        {
            if (button == null || upgrade == null) return;

            bool canAfford = UpgradeManager.Instance.CanAffordUpgrade(upgrade);
            button.interactable = canAfford;
        }
        
        private void UpdateGoldDisplay()
        {
            if (playerGoldText != null && GoldManager.Instance != null)
            {
                playerGoldText.text = $"Or: {GoldManager.Instance.CurrentGold}";
            }
        }
        
        public void PurchaseUpgrade(UpgradeData upgrade)
        {
            if (upgrade == null || UpgradeManager.Instance == null) return;

            bool success = UpgradeManager.Instance.PurchaseUpgrade(upgrade);

            if (success)
            {
                Debug.Log($"Amelioration {upgrade.UpgradeName} achetee");
                UpdateUI();

                // TODO: Jouer SFX d'achat
            }
            else
            {
                Debug.Log($"Impossible d'acheter {upgrade.UpgradeName}");
                // TODO: Jouer SFX d'erreur
            }
        }
        
        public void OpenMerchant()
        {
            if (merchantPanel != null)
            {
                merchantPanel.SetActive(true);
            }

            UpdateUI();
            Time.timeScale = 0f;
        }
        
        public void CloseMerchant()
        {
            if (merchantPanel != null)
            {
                merchantPanel.SetActive(false);
            }

            Time.timeScale = 1f;
        }
    }
}