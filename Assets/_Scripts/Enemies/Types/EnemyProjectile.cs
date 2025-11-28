using _Scripts.Player.Health;
using UnityEngine;

namespace _Scripts.Enemies.Types
{
    [RequireComponent(typeof(Rigidbody))]
    public class EnemyProjectile : MonoBehaviour
    {
        [Header("Projectile Settings")]
        [SerializeField]
        [Tooltip("VFX a jouer lors de l'impact")]
        private GameObject impactVFX;

        [SerializeField]
        [Tooltip("Son a jouer lors de l'impact")]
        private AudioClip impactSound;

        private Vector3 direction;
        private float speed;
        private float damage;
        private float lifetime;
        private bool hasHit = false;

        private Rigidbody rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        public void Initialize(Vector3 direction, float speed, float damage, float lifetime)
        {
            this.direction = direction.normalized;
            this.speed = speed;
            this.damage = damage;
            this.lifetime = lifetime;

            if (rb != null)
            {
                rb.linearVelocity = this.direction * this.speed;
                rb.useGravity = false;
            }

            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasHit) return;

            if (other.CompareTag("Player"))
            {
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log($"Projectile touche le joueur pour {damage} degats");
                }

                OnHit(other.transform.position);
            }
            else if (other.CompareTag("Ground") || other.CompareTag("Wall") || other.CompareTag("Obstacle"))
            {
                OnHit(other.ClosestPoint(transform.position));
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasHit) return;

            if (collision.gameObject.CompareTag("Player"))
            {
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log($"Projectile touche le joueur pour {damage} degats");
                }
            }

            OnHit(collision.contacts[0].point);
        }

        private void OnHit(Vector3 hitPosition)
        {
            if (hasHit) return;
            hasHit = true;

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
    }
}