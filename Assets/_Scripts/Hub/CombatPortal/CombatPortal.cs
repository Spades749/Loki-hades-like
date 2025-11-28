using _Scripts.Audio.SFXManager;
using _Scripts.Core.GameState;
using _Scripts.Core.SceneManagement;
using _Scripts.Player.Interaction;
using UnityEngine;

namespace _Scripts.Hub.CombatPortal
{
    public class CombatPortal : MonoBehaviour, IInteractable
    {
        [Header("Visual")]
        [SerializeField]
        private ParticleSystem portalEffect;

        [SerializeField]
        private AudioClip portalSound;

        [Header("Settings")]
        [SerializeField]
        private SceneName combatScene = SceneName.CombatArena_Skined;
        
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
            if (portalSound != null && SFXManager.Instance != null)
            {
                SFXManager.Instance.PlaySound2D(portalSound);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}