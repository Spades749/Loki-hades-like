using TMPro;
using UnityEngine;

namespace _Scripts.UI.HUD
{
    public class WaveDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        [Tooltip("Texte affichant la vague")]
        private TextMeshProUGUI waveText;

        [Header("Format")]
        [SerializeField]
        [Tooltip("Prefixe du texte (ex: 'Nuit ')")]
        private string textPrefix = "Nuit ";

        [SerializeField]
        [Tooltip("Suffixe du texte (ex: '/10')")]
        private string textSuffix = "";

        private int currentWave;

        public void UpdateWave(int waveNumber)
        {
            currentWave = waveNumber;
            UpdateWaveText();
        }

        private void UpdateWaveText()
        {
            if (waveText != null)
            {
                waveText.text = $"{textPrefix}{currentWave}{textSuffix}";
            }
        }

        public void Initialize(int waveNumber)
        {
            currentWave = waveNumber;
            UpdateWaveText();
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void SetWaveImmediate(int waveNumber)
        {
            currentWave = waveNumber;
            UpdateWaveText();
        }
    }
}