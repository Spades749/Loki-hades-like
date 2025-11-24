using UnityEngine;
using Loki.Core.SceneManagement;
using Loki.Core.GameState;

namespace Loki.Hub.Interactables
{
    public class CombatPortal : MonoBehaviour, Interactions.IInteractable
    {
        [Header("Visual")]
        [SerializeField]
        [Tooltip("Particules du portail")]
        private ParticleSystem portalEffect;

        [SerializeField]
        [Tooltip("Son du portail")]
        private AudioClip portalSound;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Scene de combat a charger")]
        private SceneName combatScene = SceneName.CombatArena;
        
        public void Interact()
        {
            if (!CanInteract()) return;

            EnterCombat();
        }
        
        public string GetInteractionPrompt()
        {
            return "Entrer en combat";
        }
        
        public bool CanInteract()
        {
            return SceneLoader.Instance != null;
        }
        
        private void EnterCombat()
        {
            Debug.Log("Entree en combat");
            
            PlayPortalEffect();
            PlayPortalSound();
            
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(combatScene, GameStateType.Combat);
            }
            else
            {
                Debug.LogError("SceneLoader non initialise");
            }
        }
        
        private void PlayPortalEffect()
        {
            if (portalEffect != null)
            {
                portalEffect.Play();
            }
        }
        
        private void PlayPortalSound()
        {
            if (portalSound != null && Audio.SFX.SFXManager.Instance != null)
            {
                Audio.SFX.SFXManager.Instance.PlaySound2D(portalSound);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}