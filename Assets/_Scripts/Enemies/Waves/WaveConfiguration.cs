using System.Collections.Generic;
using _Scripts.Enemies.Spawning;
using _Scripts.Enemies.Types;
using UnityEngine;

namespace _Scripts.Enemies.Waves
{
    [CreateAssetMenu(fileName = "WaveConfiguration", menuName = "Loki/Enemies/Wave Configuration")]
    public class WaveConfiguration : ScriptableObject
    {
        [Header("Wave Settings")]
        [SerializeField]
        [Tooltip("Nombre de base d'ennemis dans la premiere vague")]
        private int baseEnemyCount = 4;

        [SerializeField]
        [Tooltip("Augmentation d'ennemis par vague")]
        private int enemyIncreasePerWave = 2;

        [SerializeField]
        [Tooltip("Nombre maximum de vagues (0 = infini)")]
        private int maxWaves = 10;

        [SerializeField]
        [Tooltip("Delai entre les vagues (secondes)")]
        private float delayBetweenWaves = 3f;

        [Header("Difficulty Scaling")]
        [SerializeField]
        [Tooltip("Multiplicateur de difficulte de base")]
        private float baseDifficultyMultiplier = 1f;

        [SerializeField]
        [Tooltip("Augmentation du multiplicateur par vague")]
        private float difficultyIncreasePerWave = 0.1f;

        [SerializeField]
        [Tooltip("Multiplicateur maximum de difficulte")]
        private float maxDifficultyMultiplier = 3f;

        [Header("Enemy Types")]
        [SerializeField]
        [Tooltip("Types d'ennemis disponibles pour les vagues")]
        private List<EnemyData> enemyTypes = new List<EnemyData>();
        
        public int BaseEnemyCount => baseEnemyCount;
        public int EnemyIncreasePerWave => enemyIncreasePerWave;
        public int MaxWaves => maxWaves;
        public float DelayBetweenWaves => delayBetweenWaves;
        public List<EnemyData> EnemyTypes => enemyTypes;

        public int CalculateEnemyCount(int waveNumber)
        {
            return baseEnemyCount + (enemyIncreasePerWave * (waveNumber - 1));
        }
        
        // Formule : Multiplier = Base + (Increase * (Wave - 1))
        public float CalculateDifficultyMultiplier(int waveNumber)
        {
            float multiplier = baseDifficultyMultiplier + (difficultyIncreasePerWave * (waveNumber - 1));
            return Mathf.Min(multiplier, maxDifficultyMultiplier);
        }
        
        public EnemyData GetRandomEnemyType()
        {
            if (enemyTypes == null || enemyTypes.Count == 0)
            {
                Debug.LogError("Aucun type d'ennemi defini dans WaveConfiguration");
                return null;
            }

            return enemyTypes[Random.Range(0, enemyTypes.Count)];
        }
        
        public List<EnemySpawnInfo> GetEnemySpawnsForWave(int waveNumber)
        {
            List<EnemySpawnInfo> spawns = new List<EnemySpawnInfo>();
            int totalEnemies = CalculateEnemyCount(waveNumber);
            float difficultyMultiplier = CalculateDifficultyMultiplier(waveNumber);

            if (enemyTypes.Count == 0) return spawns;
    
            int enemiesPerType = Mathf.CeilToInt(totalEnemies / (float)enemyTypes.Count);

            foreach (EnemyData enemyType in enemyTypes)
            {
                spawns.Add(new EnemySpawnInfo
                {
                    enemyData = enemyType,
                    count = enemiesPerType,
                    difficultyMultiplier = difficultyMultiplier
                });
            }

            return spawns;
        }
        
        public string GetConfigurationSummary()
        {
            return $"Vagues : {(maxWaves > 0 ? maxWaves.ToString() : "Infinies")}\n" +
                   $"Ennemis vague 1 : {baseEnemyCount}\n" +
                   $"Augmentation : +{enemyIncreasePerWave} par vague\n" +
                   $"Difficulte : x{baseDifficultyMultiplier} -> x{maxDifficultyMultiplier}\n" +
                   $"Types d'ennemis : {enemyTypes.Count}";
        }

        private void OnValidate()
        {
            baseEnemyCount = Mathf.Max(1, baseEnemyCount);
            enemyIncreasePerWave = Mathf.Max(0, enemyIncreasePerWave);
            maxWaves = Mathf.Max(0, maxWaves);
            delayBetweenWaves = Mathf.Max(0f, delayBetweenWaves);
            baseDifficultyMultiplier = Mathf.Max(0.1f, baseDifficultyMultiplier);
            difficultyIncreasePerWave = Mathf.Max(0f, difficultyIncreasePerWave);
            maxDifficultyMultiplier = Mathf.Max(baseDifficultyMultiplier, maxDifficultyMultiplier);
        }
    }
}