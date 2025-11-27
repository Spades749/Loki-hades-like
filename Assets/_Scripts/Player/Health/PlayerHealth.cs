using UnityEngine;
using Loki.Player.Stats;
using Loki.Core.Events;

namespace Loki.Player.Health
{
    public class PlayerHealth : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("ScriptableObject des stats du joueur")]
        private PlayerStatsData playerStats;

        [Header("Events")]
        [SerializeField]
        [Tooltip("Declenche quand le joueur prend des degats")]
        private FloatGameEvent onPlayerDamaged;

        [SerializeField]
        [Tooltip("Declenche quand le joueur est soigne")]
        private FloatGameEvent onPlayerHealed;

        [SerializeField]
        [Tooltip("Declenche quand le joueur meurt")]
        private GameEvent onPlayerDeath;

        [Header("Invincibility")]
        [SerializeField]
        [Tooltip("Duree d'invincibilite apres avoir pris des degats")]
        private float invincibilityDuration = 1f;

        private float lastDamageTime = -999f;
        private bool isDead = false;
        
        public bool IsInvincible => Time.time - lastDamageTime < invincibilityDuration;
        public bool IsDead => isDead;
        public float CurrentHealth => playerStats.CurrentHealth;
        public float MaxHealth => playerStats.MaxHealth;
        public float HealthPercentage => CurrentHealth / MaxHealth;

        private void Awake()
        {
            if (playerStats == null)
            {
                Debug.LogError("PlayerStatsData non assigne dans PlayerHealth");
            }
        }

        private void OnEnable()
        {
            if (playerStats != null)
            {
                playerStats.OnHealthChanged += OnHealthChanged;
            }
        }

        private void OnDisable()
        {
            if (playerStats != null)
            {
                playerStats.OnHealthChanged -= OnHealthChanged;
            }
        }
        
        public void TakeDamage(float rawDamage)
        {
            if (isDead || IsInvincible)
            {
                return;
            }
            
            float finalDamage = DamageCalculator.ApplyDefense(rawDamage, playerStats.Defense);
            
            playerStats.ModifyHealth(-finalDamage);

            lastDamageTime = Time.time;

            Debug.Log($"Joueur prend {finalDamage:F1} degats (bruts: {rawDamage:F1}, defense: {playerStats.Defense:F1})");
            
            onPlayerDamaged?.Raise(finalDamage);
            
            if (playerStats.IsDead())
            {
                Die();
            }
        }
        
        public void Heal(float amount)
        {
            if (isDead)
            {
                return;
            }

            float healthBefore = playerStats.CurrentHealth;
            playerStats.ModifyHealth(amount);
            float actualHealing = playerStats.CurrentHealth - healthBefore;

            if (actualHealing > 0)
            {
                Debug.Log($"Joueur soigne de {actualHealing:F1} PV");
                onPlayerHealed?.Raise(actualHealing);
            }
        }
        
        public void HealToFull()
        {
            Heal(playerStats.MaxHealth);
        }
        
        private void Die()
        {
            if (isDead)
            {
                return;
            }

            isDead = true;

            Debug.Log("Joueur mort");
            
            onPlayerDeath?.Raise();
            
            if (Loki.Core.GameManagement.GameOverManager.Instance != null)
            {
                Loki.Core.GameManagement.GameOverManager.Instance.TriggerDefeat();
            }
            else
            {
                Debug.LogError("GameOverManager.Instance est null - Defaite non declenchee !");
            }
        }
        
        public void Respawn()
        {
            isDead = false;
            playerStats.SetHealthToOne();
            lastDamageTime = Time.time;

            Debug.Log("Joueur ressuscite avec 1 PV");
        }
        
        private void OnHealthChanged(float oldHealth, float newHealth)
        {
            
        }
        
        public void SetInvincible(float duration)
        {
            lastDamageTime = Time.time;
            invincibilityDuration = duration;
        }
    }
}