using Loki.Player.Stats;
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
        
        [Header("Player Stats Reference")]
        [SerializeField]
        private PlayerStatsData playerStatsData;
        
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

        public void AddPhisicalAttack()
        {
            if (playerStatsData == null)
            {
                playerStatsData = FindObjectOfType<PlayerStatsData>();
            }

            if (playerStatsData != null)
            {
                playerStatsData.IncreaseStat(StatType.PhysicalAttack, 5f);
            }
            else
            {
                Debug.LogError("PlayerStatsData introuvable : assigner dans l'inspecteur ou s'assurer qu'il existe dans la scène.");
            }
        }
        public void AddMagicalAttack()
        {
            if (playerStatsData == null)
            {
                playerStatsData = FindObjectOfType<PlayerStatsData>();
            }

            if (playerStatsData != null)
            {
                playerStatsData.IncreaseStat(StatType.MagicalAttack, 5f);
            }
            else
            {
                Debug.LogError("PlayerStatsData introuvable : assigner dans l'inspecteur ou s'assurer qu'il existe dans la scène.");
            }
        }
        public void AddDefence()
        {
            if (playerStatsData == null)
            {
                playerStatsData = FindObjectOfType<PlayerStatsData>();
            }

            if (playerStatsData != null)
            {
                playerStatsData.IncreaseStat(StatType.Defense, 5f);
            }
            else
            {
                Debug.LogError("PlayerStatsData introuvable : assigner dans l'inspecteur ou s'assurer qu'il existe dans la scène.");
            }
        }
        public void AddLuck()
        {
            if (playerStatsData == null)
            {
                playerStatsData = FindObjectOfType<PlayerStatsData>();
            }

            if (playerStatsData != null)
            {
                playerStatsData.IncreaseStat(StatType.Luck, 5f);
            }
            else
            {
                Debug.LogError("PlayerStatsData introuvable : assigner dans l'inspecteur ou s'assurer qu'il existe dans la scène.");
            }
        }
        public void AddHealth()
        {
            if (playerStatsData == null)
            {
                playerStatsData = FindObjectOfType<PlayerStatsData>();
            }

            if (playerStatsData != null)
            {
                playerStatsData.IncreaseStat(StatType.MaxHealth, 10f);
            }
            else
            {
                Debug.LogError("PlayerStatsData introuvable : assigner dans l'inspecteur ou s'assurer qu'il existe dans la scène."); 
            }
            
        }
    }
}