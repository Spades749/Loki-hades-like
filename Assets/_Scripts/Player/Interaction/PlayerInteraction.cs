using _Scripts.Player.Controllers;
using UnityEngine;

namespace _Scripts.Player.Interaction
{
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField]
        [Tooltip("Rayon de detection des interactables")]
        private float interactionRadius = 2f;

        [SerializeField]
        [Tooltip("Layers des objets interactables")]
        private LayerMask interactableLayer;

        [Header("References")]
        [SerializeField]
        [Tooltip("Input handler du joueur")]
        private PlayerInputHandler inputHandler;

        [Header("UI")]
        [SerializeField]
        [Tooltip("Prefab du prompt d'interaction")]
        private GameObject interactionPromptPrefab;

        private IInteractable currentInteractable;
        private GameObject currentPromptInstance;

        private void Awake()
        {
            if (inputHandler == null)
            {
                inputHandler = GetComponent<PlayerInputHandler>();
            }
        }

        private void Update()
        {
            DetectInteractables();
            CheckInteractionInput();
        }
        
        private void DetectInteractables()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRadius, interactableLayer);

            IInteractable closestInteractable = null;
            float closestDistance = float.MaxValue;
            
            foreach (Collider col in colliders)
            {
                IInteractable interactable = col.GetComponent<IInteractable>();
                
                if (interactable != null && interactable.CanInteract())
                {
                    float distance = Vector3.Distance(transform.position, col.transform.position);
                    
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestInteractable = interactable;
                    }
                }
            }
            
            if (closestInteractable != currentInteractable)
            {
                currentInteractable = closestInteractable;
                UpdateInteractionPrompt();
            }
        }
        
        private void CheckInteractionInput()
        {
            if (inputHandler == null || currentInteractable == null) return;

            if (inputHandler.InputData.interactPressed)
            {
                currentInteractable.Interact();
            }
        }
        
        private void UpdateInteractionPrompt()
        {
            if (currentPromptInstance != null)
            {
                Destroy(currentPromptInstance);
                currentPromptInstance = null;
            }
            
            if (currentInteractable != null && interactionPromptPrefab != null)
            {
                currentPromptInstance = Instantiate(interactionPromptPrefab, transform);
                
                // TODO: Mettre a jour le texte du prompt avec currentInteractable.GetInteractionPrompt()
                
                Debug.Log($"Appuyez sur E pour: {currentInteractable.GetInteractionPrompt()}");
            }
        }
        
        public void ForceInteract(IInteractable interactable)
        {
            if (interactable != null && interactable.CanInteract())
            {
                interactable.Interact();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}