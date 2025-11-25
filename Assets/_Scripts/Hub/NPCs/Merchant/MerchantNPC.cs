using UnityEngine;
using Loki.UI.Shop;

namespace Loki.Hub.Interactables
{
    public class MerchantNPC : MonoBehaviour, Interactions.IInteractable
    {
        [Header("UI Reference")]
        [SerializeField]
        [Tooltip("UI du marchand")]
        private MerchantUI merchantUI;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Nom du marchand")]
        private string merchantName = "Brok le Forgeron";
        
        public void Interact()
        {
            if (!CanInteract()) return;

            OpenShop();
        }
        
        public string GetInteractionPrompt()
        {
            return $"Parler a {merchantName}";
        }
        
        public bool CanInteract()
        {
            return true;
        }
        
        private void OpenShop()
        {
            if (merchantUI == null)
            {
                merchantUI = FindFirstObjectByType<MerchantUI>();
            }

            if (merchantUI != null)
            {
                merchantUI.OpenMerchant();
                Debug.Log($"Interface du marchand ouverte");
            }
            else
            {
                Debug.LogError("MerchantUI non trouve");
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}