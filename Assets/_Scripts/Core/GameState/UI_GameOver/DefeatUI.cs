using TMPro;
using UnityEngine;

namespace _Scripts.Core.GameState.UI_GameOver
{
    public class DefeatUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField]
        private TextMeshProUGUI defeatText;

        [SerializeField]
        private TextMeshProUGUI infoText;
        
        public void ShowDefeat()
        {
            if (defeatText != null)
            {
                defeatText.text = "DEFAITE";
            }

            if (infoText != null)
            {
                infoText.text = "Vous avez ete vaincu...\n Retour au Hub...";
            }

            gameObject.SetActive(true);
        }
    }
}