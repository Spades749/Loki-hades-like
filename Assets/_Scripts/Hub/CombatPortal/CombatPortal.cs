using _Scripts.Audio.SFXManager;
using _Scripts.Core.GameState;
using _Scripts.Core.SceneManagement;
using _Scripts.Player.Interaction;
using UnityEngine;

namespace _Scripts.Hub.CombatPortal
{
    /// <summary>
    /// Portail vers l'arene de combat dans le Hub.
    /// Charge la scene de combat quand le joueur interagit.
    /// </summary>
    public class CombatPortal : MonoBehaviour, IInteractable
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
        private SceneName combatScene = SceneName.CombatArena_Skined;

        /// <summary>
        /// Interact implementation
        /// </summary>
        public void Interact()
        {
            if (!CanInteract()) return;

            EnterCombat();
        }

        /// <summary>
        /// GetInteractionPrompt implementation
        /// </summary>
        public string GetInteractionPrompt()
        {
            return "Entrer en combat";
        }

        /// <summary>
        /// CanInteract implementation
        /// </summary>
        public bool CanInteract()
        {
            // Verifie que le systeme de scene loading est pret
            return SceneLoader.Instance != null;
        }

        /// <summary>
        /// Charge la scene de combat
        /// </summary>
        private void EnterCombat()
        {
            Debug.Log("Entree en combat");

            // Joue les effets
            PlayPortalEffect();
            PlayPortalSound();

            // Charge la scene de combat
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(combatScene, GameStateType.Combat);
            }
            else
            {
                Debug.LogError("SceneLoader non initialise");
            }
        }

        /// <summary>
        /// Joue l'effet visuel du portail
        /// </summary>
        private void PlayPortalEffect()
        {
            if (portalEffect != null)
            {
                portalEffect.Play();
            }
        }

        /// <summary>
        /// Joue le son du portail
        /// </summary>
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