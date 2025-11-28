using _Scripts.Audio.SFXManager;
using _Scripts.Player.Health;
using _Scripts.Player.Interaction;
using UnityEngine;

namespace _Scripts.Hub.Fountain
{
    public class HealingFountain : MonoBehaviour, IInteractable
    {
        [Header("Visual Feedback")]
        [SerializeField]
        [Tooltip("Particules jouees lors de la guerison")]
        private ParticleSystem healEffect;

        [SerializeField]
        [Tooltip("Son joue lors de la guerison")]
        private AudioClip healSound;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Cooldown entre utilisations (secondes)")]
        private float cooldownDuration = 5f;

        private float lastUseTime = -999f;
        
        public void Interact()
        {
            if (!CanInteract()) return;
            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("Joueur non trouve");
                return;
            }

            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.HealToFull();
                
                Debug.Log("Fontaine utilisee - Vie restauree");
                
                PlayHealEffect();
                PlayHealSound();
                
                lastUseTime = Time.time;
            }
        }
        
        public string GetInteractionPrompt()
        {
            if (!CanInteract())
            {
                float remainingCooldown = cooldownDuration - (Time.time - lastUseTime);
                return $"Fontaine (disponible dans {Mathf.CeilToInt(remainingCooldown)}s)";
            }

            return "Se soigner (gratuit)";
        }
        
        public bool CanInteract()
        {
            return Time.time >= lastUseTime + cooldownDuration;
        }

        private void PlayHealEffect()
        {
            if (healEffect != null)
            {
                healEffect.Play();
            }
        }
        
        private void PlayHealSound()
        {
            if (healSound != null && SFXManager.Instance != null)
            {
                SFXManager.Instance.PlaySound2D(healSound);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}