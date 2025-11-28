using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.UI.HUD
{
    public class HealthDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        [Tooltip("Image de la barre de vie (fill)")]
        private Image healthBarFill;

        [SerializeField]
        [Tooltip("Texte affichant la vie numerique")]
        private TextMeshProUGUI healthText;

        [SerializeField]
        [Tooltip("Barre de vie secondaire (animation de perte)")]
        private Image healthBarBackground;

        [Header("Animation")]
        [SerializeField]
        [Tooltip("Vitesse d'animation de la barre")]
        private float animationSpeed = 5f;

        [SerializeField]
        [Tooltip("Delai avant l'animation de la barre secondaire")]
        private float backgroundAnimationDelay = 0.3f;

        [Header("Colors")]
        [SerializeField]
        [Tooltip("Couleur quand la vie est haute")]
        private Color highHealthColor = Color.green;

        [SerializeField]
        [Tooltip("Couleur quand la vie est moyenne")]
        private Color mediumHealthColor = Color.yellow;

        [SerializeField]
        [Tooltip("Couleur quand la vie est basse")]
        private Color lowHealthColor = Color.red;

        [SerializeField]
        [Tooltip("Seuil de vie basse (pourcentage)")]
        [Range(0f, 1f)]
        private float lowHealthThreshold = 0.25f;

        [SerializeField]
        [Tooltip("Seuil de vie moyenne (pourcentage)")]
        [Range(0f, 1f)]
        private float mediumHealthThreshold = 0.5f;

        private float targetFillAmount;
        private float currentFillAmount;
        private float backgroundFillAmount;
        private float backgroundAnimationTimer;

        private void Update()
        {
            AnimateHealthBar();
        }

        public void UpdateHealth(float currentHealth, float maxHealth)
        {
            if (maxHealth <= 0)
            {
                Debug.LogWarning("MaxHealth est zero ou negatif");
                return;
            }

            float healthPercentage = Mathf.Clamp01(currentHealth / maxHealth);
            targetFillAmount = healthPercentage;

            backgroundAnimationTimer = backgroundAnimationDelay;
            UpdateHealthText(currentHealth, maxHealth);
            UpdateHealthColor(healthPercentage);
        }

        private void AnimateHealthBar()
        {
            if (healthBarFill == null) return;
            
            currentFillAmount = Mathf.Lerp(currentFillAmount, targetFillAmount, animationSpeed * Time.deltaTime);
            healthBarFill.fillAmount = currentFillAmount;
            
            if (healthBarBackground != null)
            {
                if (backgroundAnimationTimer > 0)
                {
                    backgroundAnimationTimer -= Time.deltaTime;
                }
                else
                {
                    backgroundFillAmount = Mathf.Lerp(backgroundFillAmount, targetFillAmount, 
                                                     animationSpeed * 0.5f * Time.deltaTime);
                    healthBarBackground.fillAmount = backgroundFillAmount;
                }
            }
        }
        
        private void UpdateHealthText(float currentHealth, float maxHealth)
        {
            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
            }
        }

        private void UpdateHealthColor(float healthPercentage)
        {
            if (healthBarFill == null) return;

            Color targetColor;

            if (healthPercentage <= lowHealthThreshold)
            {
                targetColor = lowHealthColor;
            }
            else if (healthPercentage <= mediumHealthThreshold)
            {
                targetColor = mediumHealthColor;
            }
            else
            {
                targetColor = highHealthColor;
            }

            healthBarFill.color = targetColor;
        }

        public void Initialize(float currentHealth, float maxHealth)
        {
            float healthPercentage = Mathf.Clamp01(currentHealth / maxHealth);
            
            targetFillAmount = healthPercentage;
            currentFillAmount = healthPercentage;
            backgroundFillAmount = healthPercentage;

            if (healthBarFill != null)
            {
                healthBarFill.fillAmount = healthPercentage;
            }

            if (healthBarBackground != null)
            {
                healthBarBackground.fillAmount = healthPercentage;
            }

            UpdateHealthText(currentHealth, maxHealth);
            UpdateHealthColor(healthPercentage);
        }
        
        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }
    }
}