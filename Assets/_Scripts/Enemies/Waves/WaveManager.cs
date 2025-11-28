using System.Collections.Generic;
using UnityEngine;
using Loki.Enemies.Spawning;
using Loki.Core.Events;
using TMPro;

namespace Loki.Enemies.Waves
{
    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance { get; private set; }

        [Header("References")]
        [SerializeField]
        [Tooltip("Spawner d'ennemis")]
        private EnemySpawner enemySpawner;

        [Header("Wave Configuration")]
        [SerializeField]
        [Tooltip("Configuration des vagues")]
        private WaveConfiguration waveConfig;

        [Header("Events")]
        [SerializeField]
        [Tooltip("Declenche quand une vague commence")]
        private IntGameEvent onWaveStarted;

        [SerializeField]
        [Tooltip("Declenche quand une vague est completee")]
        private IntGameEvent onWaveCompleted;

        [SerializeField]
        [Tooltip("Declenche quand toutes les vagues sont terminees")]
        private GameEvent onAllWavesCompleted;

        
        [Header("Events")]
        [SerializeField]
        [Tooltip("Declenche quand une vague commence")]
        private TextMeshProUGUI waveIndicatorText;
        
        private int currentWaveNumber = 0;
        private bool isWaveActive = false;
        private bool allWavesCompleted = false;

        public int CurrentWaveNumber => currentWaveNumber;
        public bool IsWaveActive => isWaveActive;
        public bool AllWavesCompleted => allWavesCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (enemySpawner == null)
            {
                enemySpawner = GetComponent<EnemySpawner>();
            }

            if (waveConfig == null)
            {
                Debug.LogError("WaveConfiguration non assignee dans WaveManager");
            }
        }
        
        public void StartWaves()
        {
            currentWaveNumber = 0;
            allWavesCompleted = false;
            StartNextWave();
        }
        
        public void StartNextWave()
        {
            if (isWaveActive)
            {
                Debug.LogWarning("Une vague est deja en cours");
                return;
            }

            currentWaveNumber++;
            isWaveActive = true;

            Debug.Log($"Vague {currentWaveNumber} commence");
            
            WaveData waveData = GenerateWaveData(currentWaveNumber);
            
            SpawnWave(waveData);
            
            onWaveStarted?.Raise(currentWaveNumber);
        }
        
        private WaveData GenerateWaveData(int waveNumber)
        {
            if (waveConfig == null)
            {
                Debug.LogError("WaveConfiguration manquante");
                return null;
            }
            
            int enemyCount = waveConfig.CalculateEnemyCount(waveNumber);
            float difficultyMultiplier = waveConfig.CalculateDifficultyMultiplier(waveNumber);

            WaveData waveData = new WaveData
            {
                waveNumber = waveNumber,
                enemyCount = enemyCount,
                difficultyMultiplier = difficultyMultiplier,
                enemySpawns = new List<EnemySpawnInfo>()
            };
            
            foreach (var enemyType in waveConfig.EnemyTypes)
            {
                waveData.enemySpawns.Add(new EnemySpawnInfo
                {
                    enemyData = enemyType,
                    count = Mathf.CeilToInt(enemyCount / (float)waveConfig.EnemyTypes.Count),
                    difficultyMultiplier = difficultyMultiplier
                });
            }

            return waveData;
        }

        private void SpawnWave(WaveData waveData)
        {
            if (enemySpawner == null || waveData == null) return;

            enemySpawner.SpawnEnemyGroup(waveData.enemySpawns);

            Debug.Log($"Vague {waveData.waveNumber}: {waveData.enemyCount} ennemis spawnes " +
                      $"(difficulte x{waveData.difficultyMultiplier:F2})");
        }

        private void Update()
        {
            if (!isWaveActive) return;
            
            waveIndicatorText.text = $"{currentWaveNumber}/{waveConfig.MaxWaves}";
            
            if (!enemySpawner.HasActiveEnemies())
            {
                CompleteWave();
            }
        }

        private void CompleteWave()
        {
            if (!isWaveActive) return;

            isWaveActive = false;

            Debug.Log($"Vague {currentWaveNumber} terminee");

            onWaveCompleted?.Raise(currentWaveNumber);
            
            if (waveConfig != null && currentWaveNumber >= waveConfig.MaxWaves)
            {
                CompleteAllWaves();
            }
            else
            {
                Invoke(nameof(StartNextWave), waveConfig.DelayBetweenWaves);
            }
        }
        
        private void CompleteAllWaves()
        {
            allWavesCompleted = true;

            Debug.Log("Toutes les vagues sont terminees - Victoire !");

            onAllWavesCompleted?.Raise();
            
            if (Loki.Core.GameManagement.GameOverManager.Instance != null)
            {
                Loki.Core.GameManagement.GameOverManager.Instance.TriggerVictory();
            }
            else
            {
                Debug.LogError("GameOverManager.Instance est null - Victoire non declenchee !");
            }
        }
        
        public void StopWaves()
        {
            isWaveActive = false;
            CancelInvoke(nameof(StartNextWave));

            if (enemySpawner != null)
            {
                enemySpawner.ClearAllEnemies();
            }

            Debug.Log("Systeme de vagues arrete");
        }
        
        public void ResetWaves()
        {
            StopWaves();
            currentWaveNumber = 0;
            allWavesCompleted = false;
        }
    }
    
    public class WaveData
    {
        public int waveNumber;
        public int enemyCount;
        public float difficultyMultiplier;
        public List<EnemySpawnInfo> enemySpawns;
    }
}