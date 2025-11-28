using _Scripts.Core.Events;
using _Scripts.Core.GameState;
using _Scripts.Player.Stats;
using UnityEngine;

namespace _Scripts.Player.Health
{
    public class PlayerHealth : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private PlayerStatsData playerStats;

        [Header("Events")]
        [SerializeField]
        private FloatGameEvent onPlayerDamaged;

        [SerializeField]
        private FloatGameEvent onPlayerHealed;

        [SerializeField]
        private GameEvent onPlayerDeath;

        [Header("Invincibility")]
        [SerializeField]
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
            
            onPlayerDeath?.Raise();
            
            if (GameOverManager.Instance != null)
            {
                GameOverManager.Instance.TriggerDefeat();
            }
            else
            {
                Debug.LogError("GameOverManager.Instance est null, Defaite non declenchee !");
            }
        }
        
        public void Respawn()
        {
            isDead = false;
            playerStats.SetHealthToOne();
            lastDamageTime = Time.time;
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