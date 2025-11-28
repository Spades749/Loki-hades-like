using _Scripts.Player.Stats;
using TMPro;
using UnityEngine;

namespace _Scripts.UI.HUD
{
    public class StatsDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        [Tooltip("Texte pour l'attaque physique")]
        private TextMeshProUGUI physicalAttackText;

        [SerializeField]
        [Tooltip("Texte pour l'attaque magique")]
        private TextMeshProUGUI magicalAttackText;

        [SerializeField]
        [Tooltip("Texte pour la defense")]
        private TextMeshProUGUI defenseText;

        [SerializeField]
        [Tooltip("Texte pour la chance")]
        private TextMeshProUGUI luckText;

        [Header("Display Settings")]
        [SerializeField]
        [Tooltip("Affiche les stats en mode compact")]
        private bool compactMode = false;

        [SerializeField]
        [Tooltip("Format du texte (ex: '{0:F1}' pour un decimal)")]
        private string numberFormat = "{0:F0}";

        public void UpdateStats(PlayerStatsData playerStats)
        {
            if (playerStats == null)
            {
                Debug.LogWarning("PlayerStatsData null dans UpdateStats");
                return;
            }

            UpdatePhysicalAttack(playerStats.PhysicalAttack);
            UpdateMagicalAttack(playerStats.MagicalAttack);
            UpdateDefense(playerStats.Defense);
            UpdateLuck(playerStats.Luck);
        }

        public void UpdatePhysicalAttack(float value)
        {
            if (physicalAttackText != null)
            {
                physicalAttackText.text = FormatStatText("ATK Phys ", value);
            }
        }
        
        public void UpdateMagicalAttack(float value)
        {
            if (magicalAttackText != null)
            {
                magicalAttackText.text = FormatStatText("ATK Mag ", value);
            }
        }
        
        public void UpdateDefense(float value)
        {
            if (defenseText != null)
            {
                float reduction = DamageCalculator.CalculateDamageReduction(value);
                
                if (compactMode)
                {
                    defenseText.text = FormatStatText("DEF", value);
                }
                else
                {
                    defenseText.text = $"DEF : {string.Format(numberFormat, value)} (-{reduction * 100f:F1}%)";
                }
            }
        }

        public void UpdateLuck(float value)
        {
            if (luckText != null)
            {
                if (compactMode)
                {
                    luckText.text = FormatStatText("LUCK", value);
                }
                else
                {
                    luckText.text = $"LUCK : {string.Format(numberFormat, value)} (+{value:F0}% or)";
                }
            }
        }

        private string FormatStatText(string statName, float value)
        {
            if (compactMode)
            {
                return string.Format(numberFormat, value);
            }
            else
            {
                return $"{statName}: {string.Format(numberFormat, value)}";
            }
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void SetCompactMode(bool compact)
        {
            compactMode = compact;
        }

        public void SetStatVisible(StatType statType, bool visible)
        {
            TextMeshProUGUI targetText = statType switch
            {
                StatType.PhysicalAttack => physicalAttackText,
                StatType.MagicalAttack => magicalAttackText,
                StatType.Defense => defenseText,
                StatType.Luck => luckText,
                _ => null
            };

            if (targetText != null)
            {
                targetText.gameObject.SetActive(visible);
            }
        }
    }
}