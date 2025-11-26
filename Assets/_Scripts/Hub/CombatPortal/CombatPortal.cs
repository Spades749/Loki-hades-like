using System.Collections;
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

        [SerializeField]
        [Tooltip("Cooldown entre utilisations")]
        private float cooldown = 2f;

        [SerializeField]
        [Tooltip("Temps max d'attente pour SceneLoader (secondes)")]
        private float maxWaitTime = 5f;

        private float lastUseTime = -999f;
        private bool isAttemptingLoad = false;
        
        public void Interact()
        {
            if (!CanInteract()) return;

            EnterCombat();
        }
        
        public string GetInteractionPrompt()
        {
            if (isAttemptingLoad)
            {
                return "Chargement...";
            }

            if (Time.time < lastUseTime + cooldown)
            {
                float remaining = cooldown - (Time.time - lastUseTime);
                return $"Portail (disponible dans {Mathf.CeilToInt(remaining)}s)";
            }

            return "Entrer en combat";
        }
        
        public bool CanInteract()
        {
            if (isAttemptingLoad) return false;
            
            return Time.time >= lastUseTime + cooldown;
        }
        
        private void EnterCombat()
        {
            lastUseTime = Time.time;
            isAttemptingLoad = true;

            Debug.Log("Entree en combat - Preparation du chargement");
            
            PlayPortalEffect();
            PlayPortalSound();

            // Lance la coroutine qui attend que SceneLoader soit pret
            StartCoroutine(WaitAndLoadScene());
        }

        private IEnumerator WaitAndLoadScene()
        {
            // Petit delai pour les effets
            yield return new WaitForSeconds(0.3f);

            if (SceneLoader.Instance != null)
            {
                Debug.Log("Attente que SceneLoader soit pret...");

                float waitTime = 0f;

                // Attend que SceneLoader.IsLoading soit false
                while (SceneLoader.Instance.IsLoading && waitTime < maxWaitTime)
                {
                    yield return new WaitForSeconds(0.1f);
                    waitTime += 0.1f;
                }

                if (waitTime >= maxWaitTime)
                {
                    Debug.LogWarning($"Timeout de {maxWaitTime}s atteint - Utilisation du fallback");
                    LoadWithUnity();
                }
                else
                {
                    Debug.Log("SceneLoader pret - Chargement de CombatArena");
                    try
                    {
                        SceneLoader.Instance.LoadScene(combatScene, GameStateType.Combat);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Erreur SceneLoader: {e.Message}");
                        LoadWithUnity();
                    }
                }
            }
            else
            {
                Debug.LogWarning("SceneLoader non disponible - Fallback Unity");
                LoadWithUnity();
            }

            isAttemptingLoad = false;
        }

        private void LoadWithUnity()
        {
            string sceneName = combatScene.ToString();
            Debug.Log($"Chargement direct avec Unity: {sceneName}");
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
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

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }
}