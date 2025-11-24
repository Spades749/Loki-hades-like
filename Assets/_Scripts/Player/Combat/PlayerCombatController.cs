using System.Collections.Generic;
using Loki.Audio.SFX;
using UnityEngine;
using Loki.Player.Controllers;
using Loki.Player.Stats;
using Loki.Combat.Attacks;
using Loki.Combat.Hitbox;

namespace Loki.Player.Combat
{
    [RequireComponent(typeof(PlayerInputHandler))]
    [RequireComponent(typeof(AttackDetector))]
    public class PlayerCombatController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("ScriptableObject des stats du joueur")]
        private PlayerStatsData playerStats;

        [Header("Attacks")]
        [SerializeField]
        [Tooltip("Donnees de l'attaque normale (physique)")]
        private AttackData normalAttack;

        [SerializeField]
        [Tooltip("Donnees de l'attaque speciale (magique)")]
        private AttackData specialAttack;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Layer des ennemis")]
        private LayerMask enemyLayer;

        private PlayerInputHandler inputHandler;
        private AttackDetector attackDetector;
        private Animator animator;
        
        private float lastNormalAttackTime = -999f;
        private float lastSpecialAttackTime = -999f;
        
        private bool isAttacking = false;
        
        public bool IsAttacking => isAttacking;
        public bool CanNormalAttack => Time.time >= lastNormalAttackTime + normalAttack.Cooldown && !isAttacking;
        public bool CanSpecialAttack => Time.time >= lastSpecialAttackTime + specialAttack.Cooldown && !isAttacking;

        private void Awake()
        {
            inputHandler = GetComponent<PlayerInputHandler>();
            attackDetector = GetComponent<AttackDetector>();
            animator = GetComponentInChildren<Animator>();

            if (playerStats == null)
            {
                Debug.LogError("PlayerStatsData non assigne dans PlayerCombatController");
            }

            if (normalAttack == null || specialAttack == null)
            {
                Debug.LogError("AttackData non assignees dans PlayerCombatController");
            }
        }

        private void Update()
        {
            HandleAttackInputs();
        }

        private void HandleAttackInputs()
        {
            PlayerInputData inputData = inputHandler.InputData;
            
            if (inputData.normalAttackPressed && CanNormalAttack)
            {
                PerformAttack(normalAttack, playerStats.PhysicalAttack);
            }
            
            if (inputData.specialAttackPressed && CanSpecialAttack)
            {
                PerformAttack(specialAttack, playerStats.MagicalAttack);
            }
        }
        
        private void PerformAttack(AttackData attackData, float attackStat)
        {
            isAttacking = true;
            
            Vector3 attackDirection = inputHandler.InputData.aimDirection;
            
            List<GameObject> targets = attackDetector.DetectTargets(
                transform.position,
                attackDirection,
                attackData.Range,
                attackData.AttackAngle
            );
            
            foreach (GameObject target in targets)
            {
                IDamageable damageable = target.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    float damage = attackData.CalculateDamage(attackStat, 0f);
                    damageable.TakeDamage(damage);
                    Debug.Log($"Attaque {attackData.AttackName}: {damage:F1} degats infliges a {target.name}");
                }
            }
            
            PlayAttackAnimation(attackData);
            
            SpawnAttackVFX(attackData, attackDirection);
            
            PlayAttackSound(attackData);
            
            if (attackData.Type == AttackType.Physical)
            {
                lastNormalAttackTime = Time.time;
            }
            else
            {
                lastSpecialAttackTime = Time.time;
            }
            
            Invoke(nameof(EndAttack), attackData.AnimationDuration);

            Debug.Log($"{attackData.AttackName} executee - {targets.Count} cible(s) touchee(s)");
        }
        
        private void PlayAttackAnimation(AttackData attackData)
        {
            if (animator != null && !string.IsNullOrEmpty(attackData.AnimationTrigger))
            {
                animator.SetTrigger(attackData.AnimationTrigger);
            }
        }
        
        private void SpawnAttackVFX(AttackData attackData, Vector3 direction)
        {
            if (attackData.VfxPrefab != null)
            {
                Vector3 spawnPosition = transform.position + attackData.VfxOffset;
                Quaternion rotation = Quaternion.LookRotation(direction);
                
                // TODO: Utiliser l'ObjectPooler quand il sera pret
                GameObject vfx = Instantiate(attackData.VfxPrefab, spawnPosition, rotation);
                Destroy(vfx, 2f);
            }
        }
        
        private void PlayAttackSound(AttackData attackData)
        {
            if (attackData.AttackSound != null)
            {
                SFXManager.Instance?.PlaySound(attackData.AttackSound, transform.position);
            }
        }

        private void EndAttack()
        {
            isAttacking = false;
        }
        
        public void SetCombatEnabled(bool enabled)
        {
            this.enabled = enabled;
            
            if (!enabled)
            {
                isAttacking = false;
            }
        }

        public void ResetCooldowns()
        {
            lastNormalAttackTime = -999f;
            lastSpecialAttackTime = -999f;
        }

        private void OnDrawGizmosSelected()
        {
            if (normalAttack == null) return;
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, normalAttack.Range);

            if (specialAttack != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(transform.position, specialAttack.Range);
            }
        }
    }
    
    public interface IDamageable
    {
        void TakeDamage(float damage);
        void Die();
    }
}