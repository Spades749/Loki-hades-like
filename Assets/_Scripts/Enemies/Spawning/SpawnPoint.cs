using UnityEngine;

namespace _Scripts.Enemies.Spawning
{
    public class SpawnPoint : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        [Tooltip("Actif par defaut")]
        private bool isActive = true;

        [SerializeField]
        [Tooltip("Peut spawner plusieurs ennemis en meme temps")]
        private bool allowMultipleSpawns = false;

        [Header("Debug")]
        [SerializeField]
        [Tooltip("Couleur du gizmo")]
        private Color gizmoColor = Color.red;

        [SerializeField]
        [Tooltip("Taille du gizmo")]
        private float gizmoSize = 0.5f;

        private bool isOccupied = false;

        public bool IsActive => isActive;
        public bool IsOccupied => isOccupied;
        public bool CanSpawn => isActive && (!isOccupied || allowMultipleSpawns);
        public Vector3 Position => transform.position;

        public void SetOccupied(bool occupied)
        {
            isOccupied = occupied;
        }

        public void SetActive(bool active)
        {
            isActive = active;
        }

        public GameObject SpawnEnemy(GameObject enemyPrefab)
        {
            if (!CanSpawn)
            {
                Debug.LogWarning($"SpawnPoint {name} ne peut pas spawner (occupe ou inactif)");
                return null;
            }

            GameObject enemy = Instantiate(enemyPrefab, Position, Quaternion.identity);
            
            if (!allowMultipleSpawns)
            {
                SetOccupied(true);
            }

            return enemy;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = isActive ? gizmoColor : Color.gray;
            Gizmos.DrawWireSphere(transform.position, gizmoSize);
            
            if (isOccupied && !allowMultipleSpawns)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(transform.position, gizmoSize * 0.5f);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, gizmoSize * 1.5f);
        }
    }
}