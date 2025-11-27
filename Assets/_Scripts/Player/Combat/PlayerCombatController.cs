using System.Collections;
using System.Collections.Generic;
using Loki.Audio.SFX;
using UnityEngine;
using Loki.Player.Controllers;
using Loki.Player.Stats;
using Loki.Combat.Attacks;
using Loki.Combat.Hitbox;
using Loki.Combat.Visual;
using static Loki.Combat.Attacks.AttackData;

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

        [SerializeField]
        [Tooltip("Visualiseur des zones d'attaque")]
        private AttackVisualizer attackVisualizer;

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

        [Header("Visual Feedback - Particle Prefabs")]
        [SerializeField]
        [Tooltip("Prefab de Particle System pour l'attaque normale")]
        private GameObject normalAttackParticlesPrefab;

        [SerializeField]
        [Tooltip("Prefab de Particle System pour l'attaque speciale")]
        private GameObject specialAttackParticlesPrefab;

        [SerializeField]
        [Tooltip("Distance devant le joueur pour spawner les particules")]
        private float particlesSpawnDistance = 1.5f;

        [SerializeField]
        [Tooltip("Hauteur des particules par rapport au joueur")]
        private float particlesHeight = 1f;

        [SerializeField]
        [Tooltip("Duree de vie des particules")]
        private float particlesLifetime = 2f;

        [Header("Screen Shake")]
        [SerializeField]
        [Tooltip("Active le screen shake")]
        private bool enableScreenShake = true;

        [SerializeField]
        [Tooltip("Duree du screen shake")]
        private float shakeDuration = 0.05f;

        [SerializeField]
        [Tooltip("Intensite du screen shake")]
        private float shakeMagnitude = 0.1f;

        private PlayerInputHandler inputHandler;
        private AttackDetector attackDetector;
        private Animator animator;
        
        private float lastNormalAttackTime = -999f;
        private float lastSpecialAttackTime = -999f;
        
        private bool isAttacking = false;
        
        public bool IsAttacking => isAttacking;
        public bool CanNormalAttack => Time.time >= lastNormalAttackTime + normalAttack.Cooldown && !isAttacking;
        public bool CanSpecialAttack => Time.time >= lastSpecialAttackTime + specialAttack.Cooldown && !isAttacking;
        
        [SerializeField]
        [Tooltip("Animator")]
        private Animator playerAnimator;

        private void Awake()
        {
            inputHandler = GetComponent<PlayerInputHandler>();
            attackDetector = GetComponent<AttackDetector>();
            animator = GetComponentInChildren<Animator>();

            if (attackVisualizer == null)
            {
                attackVisualizer = GetComponent<AttackVisualizer>();
            }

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
                PerformAttack(normalAttack, playerStats.PhysicalAttack, normalAttackParticlesPrefab, false);
                playerAnimator.SetTrigger("normalAttack");
            }
            
            if (inputData.specialAttackPressed && CanSpecialAttack)
            {
                PerformAttack(specialAttack, playerStats.MagicalAttack, specialAttackParticlesPrefab, true);
                playerAnimator.SetTrigger("MagicAttack");
            }
        }
        
        private void PerformAttack(AttackData attackData, float attackStat, GameObject particlesPrefab, bool isSpecialAttack)
        {
            isAttacking = true;
            
            Vector3 attackDirection = inputHandler.InputData.aimDirection;
            
            List<GameObject> targets;
            
            if (attackData.Shape == AttackShape.Rectangle)
            {
                targets = attackDetector.DetectTargetsRectangular(
                    transform.position,
                    attackDirection,
                    attackData.RectangleLength,
                    attackData.RectangleWidth
                );
                
                if (attackVisualizer != null)
                {
                    attackVisualizer.ShowRectangleAttackZone(
                        transform.position + Vector3.up * 0.5f,
                        attackDirection,
                        attackData.RectangleLength,
                        attackData.RectangleWidth,
                        isSpecialAttack
                    );
                }
            }
            else
            {
                targets = attackDetector.DetectTargets(
                    transform.position,
                    attackDirection,
                    attackData.Range,
                    attackData.AttackAngle
                );
                
                if (attackVisualizer != null)
                {
                    attackVisualizer.ShowAttackZone(
                        transform.position + Vector3.up * 0.5f,
                        attackDirection,
                        attackData.Range,
                        attackData.AttackAngle,
                        isSpecialAttack
                    );
                }
            }
            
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
            SpawnAttackParticles(particlesPrefab, attackDirection);
            SpawnAttackVFX(attackData, attackDirection);
            PlayAttackSound(attackData);
            
            if (enableScreenShake)
            {
                StartCoroutine(ScreenShake(shakeDuration, shakeMagnitude));
            }
            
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

        private void SpawnAttackParticles(GameObject particlesPrefab, Vector3 direction)
        {
            if (particlesPrefab == null) return;
            
            Vector3 spawnPosition = transform.position 
                                  + Vector3.up * particlesHeight 
                                  + direction.normalized * particlesSpawnDistance;
            
            Quaternion rotation = Quaternion.LookRotation(direction);
            GameObject particlesInstance = Instantiate(particlesPrefab, spawnPosition, rotation);
            
            ParticleSystem ps = particlesInstance.GetComponent<ParticleSystem>();
            if (ps != null && !ps.isPlaying)
            {
                ps.Play();
            }
            
            Destroy(particlesInstance, particlesLifetime);
        }

        private IEnumerator ScreenShake(float duration, float magnitude)
        {
            UnityEngine.Camera mainCamera = UnityEngine.Camera.main;
            if (mainCamera == null) yield break;

            Vector3 originalPosition = mainCamera.transform.localPosition;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;

                mainCamera.transform.localPosition = originalPosition + new Vector3(x, y, 0);

                elapsed += Time.deltaTime;
                yield return null;
            }

            mainCamera.transform.localPosition = originalPosition;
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