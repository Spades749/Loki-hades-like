using TMPro;
using UnityEngine;

namespace _Scripts.Core.GameState.UI_GameOver
{
    public class DefeatUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField]
        [Tooltip("Texte de defaite")]
        private TextMeshProUGUI defeatText;

        [SerializeField]
        [Tooltip("Texte d'information")]
        private TextMeshProUGUI infoText;
        
        public void ShowDefeat()
        {
            if (defeatText != null)
            {
                defeatText.text = "DEFAITE";
            }

            if (infoText != null)
            {
                infoText.text = "Vous avez ete vaincu...\nRetour au Hub...";
            }

            gameObject.SetActive(true);
        }
    }
}