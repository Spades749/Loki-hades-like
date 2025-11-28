using _Scripts.Player.Health;
using UnityEngine;

namespace _Scripts.Enemies.Types
{
    [RequireComponent(typeof(Rigidbody))]
    public class EnemyProjectile : MonoBehaviour
    {
        [Header("Projectile Settings")]
        [SerializeField]
        private GameObject impactVFX;

        [SerializeField]
        private AudioClip impactSound;

        [Header("Debug")]
        [SerializeField]
        private bool debugMode = true;

        private Vector3 direction;
        private float speed;
        private float damage;
        private float lifetime;
        private bool hasHit = false;

        private Rigidbody rb;

        private Vector3 lastPosition;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            lastPosition = transform.position;
            
            if (debugMode)
            {
                Debug.Log($"EnemyProjectile {gameObject.name} créé");
                
                Collider col = GetComponent<Collider>();
                if (col == null)
                {
                    Debug.LogError($"COLLIDER MANQUANT sur {gameObject.name} !");
                }
                else
                {
                    Debug.Log($"Collider trouvé: {col.GetType().Name}, IsTrigger={col.isTrigger}");
                }
                
                if (rb == null)
                {
                    Debug.LogError($"RIGIDBODY MANQUANT sur {gameObject.name} !");
                }
            }
        }

        private void FixedUpdate()
        {
            if (!hasHit)
            {
                Vector3 currentPosition = transform.position;
                Vector3 direction = currentPosition - lastPosition;
                float distance = direction.magnitude;
                
                if (distance > 0.01f)
                {
                    if (Physics.Raycast(lastPosition, direction.normalized, out RaycastHit hit, distance))
                    {
                        if (hit.collider.CompareTag("Player"))
                        {
                            if (debugMode)
                            {
                                Debug.Log($"Raycast manuel détecte le joueur: {hit.collider.name}");
                            }
                            
                            PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                            if (playerHealth == null)
                            {
                                playerHealth = hit.collider.GetComponentInParent<PlayerHealth>();
                            }
                            
                            if (playerHealth != null)
                            {
                                playerHealth.TakeDamage(damage);
                            }
                            
                            OnHit(hit.point);
                        }
                    }
                }
                
                lastPosition = currentPosition;
            }
        }

        public void Initialize(Vector3 direction, float speed, float damage, float lifetime)
        {
            this.direction = direction.normalized;
            this.speed = speed;
            this.damage = damage;
            this.lifetime = lifetime;
            
            gameObject.layer = LayerMask.NameToLayer("Default");

            if (rb != null)
            {
                rb.linearVelocity = this.direction * this.speed;
                rb.useGravity = false;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                rb.isKinematic = false;
                
                if (debugMode)
                {
                    Debug.Log($"Projectile initialisé : dégâts={damage}, vitesse={speed}, direction={direction}, layer={gameObject.layer}, collisionMode={rb.collisionDetectionMode}");
                }
            }
            else
            {
                Debug.LogError($"Rigidbody manquant sur {gameObject.name}");
            }

            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasHit) return;

            if (debugMode)
            {
                Debug.Log($"Projectile OnTriggerEnter avec {other.name} (tag : {other.tag})");
            }

            if (other.CompareTag("Player"))
            {
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth == null)
                {
                    playerHealth = other.GetComponentInParent<PlayerHealth>();
                }
                
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
                else
                {
                    Debug.LogError($"PlayerHealth NON TROUVE sur {other.name} ou son parent !");
                }

                OnHit(other.transform.position);
            }
            else if (other.CompareTag("Ground") || other.CompareTag("Wall") || other.CompareTag("Obstacle"))
            {
                if (debugMode)
                {
                    Debug.Log($"Projectile touche un obstacle : {other.name}");
                }
                OnHit(other.ClosestPoint(transform.position));
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasHit) return;

            if (debugMode)
            {
                Debug.Log($"Projectile OnCollisionEnter avec {collision.gameObject.name} (tag : {collision.gameObject.tag})");
            }

            if (collision.gameObject.CompareTag("Player"))
            {
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth == null)
                {
                    playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();
                }
                
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
                else
                {
                    Debug.LogError($"PlayerHealth NON TROUVE sur {collision.gameObject.name} ou son parent !");
                }
            }

            OnHit(collision.contacts[0].point);
        }

        private void OnHit(Vector3 hitPosition)
        {
            if (hasHit) return;
            hasHit = true;

            if (debugMode)
            {
                Debug.Log($"Projectile détruit à la position {hitPosition}");
            }

            SpawnImpactVFX(hitPosition);
            PlayImpactSound(hitPosition);

            Destroy(gameObject);
        }

        private void SpawnImpactVFX(Vector3 position)
        {
            if (impactVFX != null)
            {
                GameObject vfx = Instantiate(impactVFX, position, Quaternion.identity);
                Destroy(vfx, 2f);
            }
        }

        private void PlayImpactSound(Vector3 position)
        {
            if (impactSound != null)
            {
                AudioSource.PlayClipAtPoint(impactSound, position);
            }
        }
        
        private void OnDrawGizmos()
        {
            if (rb != null && rb.linearVelocity.magnitude > 0.1f)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawRay(transform.position, rb.linearVelocity.normalized * 2f);
            }
        }
    }
}