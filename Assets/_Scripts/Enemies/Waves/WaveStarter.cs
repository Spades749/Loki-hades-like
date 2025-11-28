using UnityEngine;

namespace _Scripts.Enemies.Waves
{
    public class WaveStarter : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        [Tooltip("Delai avant de demarrer les vagues")]
        private float startDelay = 3f;

        private void Start()
        {
            Invoke(nameof(StartWaves), startDelay);
        }

        private void StartWaves()
        {
            if (WaveManager.Instance != null)
            {
                WaveManager.Instance.StartWaves();
                Debug.Log("Vagues demarrees");
            }
            else
            {
                Debug.LogError("WaveManager.Instance est null");
            }
        }
    }
}