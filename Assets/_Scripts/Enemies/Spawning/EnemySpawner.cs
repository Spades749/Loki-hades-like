using System.Collections.Generic;
using _Scripts.Enemies.Types;
using UnityEngine;

namespace _Scripts.Enemies.Spawning
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Points")]
        [SerializeField]
        [Tooltip("Points de spawn dans l'arene")]
        private Transform[] spawnPoints;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Decalage vertical du spawn")]
        private float spawnHeightOffset = 0.5f;

        [SerializeField]
        [Tooltip("Effet visuel au spawn")]
        private GameObject spawnVFX;
        
        private List<GameObject> activeEnemies = new List<GameObject>();
        
        public int ActiveEnemyCount => activeEnemies.Count;
        public List<GameObject> ActiveEnemies => new List<GameObject>(activeEnemies);

        private void Start()
        {
            ValidateSpawnPoints();
        }

        private void ValidateSpawnPoints()
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                Debug.LogWarning("Aucun spawn point configure sur EnemySpawner");
            }
        }

        public GameObject SpawnEnemy(EnemyData enemyData, float difficultyMultiplier = 1f)
        {
            if (enemyData == null)
            {
                Debug.LogError("EnemyData null dans SpawnEnemy");
                return null;
            }

            Vector3 spawnPosition = GetRandomSpawnPosition();
            return SpawnEnemyAt(enemyData, spawnPosition, difficultyMultiplier);
        }

        public GameObject SpawnEnemyAt(EnemyData enemyData, Vector3 position, float difficultyMultiplier = 1f)
        {
            if (enemyData == null || enemyData.Prefab == null)
            {
                Debug.LogError("EnemyData ou Prefab null");
                return null;
            }

            position.y += spawnHeightOffset;
            
            GameObject enemy = enemyData.SpawnEnemy(position, Quaternion.identity);

            if (enemy != null)
            {
                BaseEnemy baseEnemy = enemy.GetComponent<BaseEnemy>();
                if (baseEnemy != null)
                {
                    baseEnemy.SetEnemyData(enemyData);
                    
                    if (difficultyMultiplier != 1f)
                    {
                        baseEnemy.ApplyDifficultyScaling(difficultyMultiplier);
                    }
                }
                else
                {
                    Debug.LogError($"BaseEnemy component non trouve sur {enemy.name}");
                }

                activeEnemies.Add(enemy);
                SpawnVFX(position);
                
            }

            return enemy;
        }

        public List<GameObject> SpawnEnemies(EnemyData enemyData, int count, float difficultyMultiplier = 1f)
        {
            List<GameObject> spawnedEnemies = new List<GameObject>();

            for (int i = 0; i < count; i++)
            {
                GameObject enemy = SpawnEnemy(enemyData, difficultyMultiplier);
                if (enemy != null)
                {
                    spawnedEnemies.Add(enemy);
                }
            }

            return spawnedEnemies;
        }

        public List<GameObject> SpawnEnemyGroup(List<EnemySpawnInfo> enemyInfos)
        {
            List<GameObject> spawnedEnemies = new List<GameObject>();

            foreach (var info in enemyInfos)
            {
                List<GameObject> enemies = SpawnEnemies(info.enemyData, info.count, info.difficultyMultiplier);
                spawnedEnemies.AddRange(enemies);
            }

            return spawnedEnemies;
        }

        private Vector3 GetRandomSpawnPosition()
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                return transform.position;
            }

            Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            return randomPoint.position;
        }

        private void SpawnVFX(Vector3 position)
        {
            if (spawnVFX != null)
            {
                GameObject vfx = Instantiate(spawnVFX, position, Quaternion.identity);
                Destroy(vfx, 2f);
            }
        }

        public void CleanupDeadEnemies()
        {
            activeEnemies.RemoveAll(enemy => enemy == null);
        }

        public void ClearAllEnemies()
        {
            foreach (GameObject enemy in activeEnemies)
            {
                if (enemy != null)
                {
                    Destroy(enemy);
                }
            }

            activeEnemies.Clear();
        }
        
        public bool HasActiveEnemies()
        {
            CleanupDeadEnemies();
            return activeEnemies.Count > 0;
        }

        private void OnDrawGizmosSelected()
        {
            if (spawnPoints == null) return;
            
            Gizmos.color = Color.red;
            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireSphere(point.position, 1f);
                    Gizmos.DrawLine(point.position, point.position + Vector3.up * 2f);
                }
            }
        }
    }
    
    [System.Serializable]
    public class EnemySpawnInfo
    {
        public EnemyData enemyData;
        public int count;
        public float difficultyMultiplier = 1f;
    }
}