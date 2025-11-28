using _Scripts.Audio.SFXManager;
using UnityEngine;

namespace _Scripts.Progression.Currency
{
    public class GoldPickup : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        [Tooltip("Montant d'or que ce pickup donne")]
        private int goldAmount = 1;

        [SerializeField]
        [Tooltip("Distance d'aimantation")]
        private float magnetRange = 5f;

        [SerializeField]
        [Tooltip("Vitesse d'aimantation vers le joueur")]
        private float magnetSpeed = 10f;

        [SerializeField]
        [Tooltip("Distance de collecte automatique")]
        private float collectRange = 1f;

        [Header("Visual")]
        [SerializeField]
        [Tooltip("Rotation automatique du pickup")]
        private bool autoRotate = true;

        [SerializeField]
        [Tooltip("Vitesse de rotation")]
        private float rotationSpeed = 90f;

        [SerializeField]
        [Tooltip("Effet visuel lors de la collecte")]
        private GameObject collectVFX;

        [Header("Audio")]
        [SerializeField]
        [Tooltip("Son de collecte")]
        private AudioClip collectSound;

        private Transform playerTransform;
        private bool isBeingMagneted = false;
        private bool isCollected = false;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            else
            {
                Debug.LogWarning("Joueur non trouve pour le GoldPickup");
            }
        }

        private void Update()
        {
            if (isCollected || playerTransform == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distanceToPlayer <= magnetRange)
            {
                MagnetToPlayer();
            }
            
            if (distanceToPlayer <= collectRange)
            {
                Collect();
            }
            
            if (autoRotate && !isBeingMagneted)
            {
                transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }
        }
        
        private void MagnetToPlayer()
        {
            isBeingMagneted = true;

            Vector3 direction = (playerTransform.position - transform.position).normalized;
            transform.position += direction * magnetSpeed * Time.deltaTime;
            
            if (autoRotate)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
        
        private void Collect()
        {
            if (isCollected) return;

            isCollected = true;
            
            if (GoldManager.Instance != null)
            {
                GoldManager.Instance.AddGold(goldAmount);
            }
            
            SpawnCollectVFX();
            PlayCollectSound();
            
            Destroy(gameObject);

            Debug.Log($"Or collecte: {goldAmount}");
        }

        private void SpawnCollectVFX()
        {
            if (collectVFX != null)
            {
                GameObject vfx = Instantiate(collectVFX, transform.position, Quaternion.identity);
                Destroy(vfx, 2f);
            }
        }
        
        private void PlayCollectSound()
        {
            if (collectSound != null)
            {
                SFXManager.Instance?.PlaySound(collectSound, transform.position);
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }
        }

        public void SetGoldAmount(int amount)
        {
            goldAmount = Mathf.Max(1, amount);
        }

        public void ForceCollect()
        {
            Collect();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, magnetRange);
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, collectRange);
        }
    }
}