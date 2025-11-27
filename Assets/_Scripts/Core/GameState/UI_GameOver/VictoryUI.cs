using UnityEngine;
using TMPro;

namespace Loki.Core.GameManagement
{
    public class VictoryUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField]
        [Tooltip("Texte de victoire")]
        private TextMeshProUGUI victoryText;

        [SerializeField]
        [Tooltip("Texte des recompenses")]
        private TextMeshProUGUI rewardsText;

        [SerializeField]
        [Tooltip("Texte d'information")]
        private TextMeshProUGUI infoText;
        
        public void ShowVictory(int goldEarned)
        {
            if (victoryText != null)
            {
                victoryText.text = "VICTOIRE !";
            }

            if (rewardsText != null)
            {
                rewardsText.text = $"Or gagne: {goldEarned}";
            }

            if (infoText != null)
            {
                infoText.text = "Retour au Hub...";
            }

            gameObject.SetActive(true);
        }
    }
}