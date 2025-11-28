using UnityEngine;

namespace _Scripts.Enemies.Types
{
    /// <summary>
    /// ScriptableObject contenant toutes les donnees de configuration d'un type d'ennemi.
    /// Permet de creer facilement de nouveaux types d'ennemis sans modifier le code.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "Loki/Enemies/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField]
        [Tooltip("Nom de l'ennemi")]
        private string enemyName = "Nouvel Ennemi";

        [SerializeField]
        [Tooltip("Prefab de l'ennemi")]
        private GameObject prefab;

        [Header("Stats")]
        [SerializeField]
        [Tooltip("Points de vie maximum")]
        private float maxHealth = 50f;

        [SerializeField]
        [Tooltip("Degats d'attaque")]
        private float attackDamage = 10f;

        [SerializeField]
        [Tooltip("Defense")]
        private float defense = 5f;

        [SerializeField]
        [Tooltip("Vitesse de deplacement")]
        private float moveSpeed = 3.5f;

        [Header("Combat")]
        [SerializeField]
        [Tooltip("Cooldown entre deux attaques (secondes)")]
        private float attackCooldown = 1f;

        [SerializeField]
        [Tooltip("Portee d'attaque")]
        private float attackRange = 1.5f;

        [SerializeField]
        [Tooltip("Portee de detection du joueur")]
        private float detectionRange = 10f;

        [Header("Rewards")]
        [SerializeField]
        [Tooltip("Quantite d'or droppee a la mort")]
        private int goldDropAmount = 5;

        [SerializeField]
        [Tooltip("Prefab du pickup d'or")]
        private GameObject goldDropPrefab;

        [Header("Visual")]
        [SerializeField]
        [Tooltip("Couleur de l'ennemi (pour differentiation)")]
        private Color enemyColor = Color.red;

        // Proprietes publiques en lecture seule
        public string EnemyName => enemyName;
        public GameObject Prefab => prefab;
        public float MaxHealth => maxHealth;
        public float AttackDamage => attackDamage;
        public float Defense => defense;
        public float MoveSpeed => moveSpeed;
        public float AttackCooldown => attackCooldown;
        public float AttackRange => attackRange;
        public float DetectionRange => detectionRange;
        public int GoldDropAmount => goldDropAmount;
        public GameObject GoldDropPrefab => goldDropPrefab;
        public Color EnemyColor => enemyColor;

        /// <summary>
        /// Cree une instance de l'ennemi a une position
        /// </summary>
        public GameObject SpawnEnemy(Vector3 position, Quaternion rotation)
        {
            if (prefab == null)
            {
                Debug.LogError($"Prefab non assigne pour {enemyName}");
                return null;
            }

            GameObject enemy = Instantiate(prefab, position, rotation);
            enemy.name = $"{enemyName}_{enemy.GetInstanceID()}";

            return enemy;
        }

        /// <summary>
        /// Applique un multiplicateur de difficulte aux stats
        /// </summary>
        public EnemyData CreateScaledVersion(float difficultyMultiplier)
        {
            EnemyData scaled = CreateInstance<EnemyData>();
            
            // Copie toutes les valeurs
            scaled.enemyName = enemyName;
            scaled.prefab = prefab;
            scaled.maxHealth = maxHealth * difficultyMultiplier;
            scaled.attackDamage = attackDamage * difficultyMultiplier;
            scaled.defense = defense * difficultyMultiplier;
            scaled.moveSpeed = moveSpeed;
            scaled.attackCooldown = attackCooldown;
            scaled.attackRange = attackRange;
            scaled.detectionRange = detectionRange;
            scaled.goldDropAmount = Mathf.RoundToInt(goldDropAmount * difficultyMultiplier);
            scaled.goldDropPrefab = goldDropPrefab;
            scaled.enemyColor = enemyColor;

            return scaled;
        }

        private void OnValidate()
        {
            // Validation des valeurs
            maxHealth = Mathf.Max(1f, maxHealth);
            attackDamage = Mathf.Max(0f, attackDamage);
            defense = Mathf.Max(0f, defense);
            moveSpeed = Mathf.Max(0.1f, moveSpeed);
            attackCooldown = Mathf.Max(0.1f, attackCooldown);
            attackRange = Mathf.Max(0.1f, attackRange);
            detectionRange = Mathf.Max(1f, detectionRange);
            goldDropAmount = Mathf.Max(0, goldDropAmount);
        }
    }
}