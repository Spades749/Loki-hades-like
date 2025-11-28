using TMPro;
using UnityEngine;

namespace _Scripts.UI.HUD
{
    public class GoldDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        [Tooltip("Texte affichant l'or")]
        private TextMeshProUGUI goldText;

        [SerializeField]
        [Tooltip("Icone de l'or (optionnel)")]
        private UnityEngine.UI.Image goldIcon;

        [Header("Animation")]
        [SerializeField]
        [Tooltip("Active l'animation de compteur")]
        private bool useCounterAnimation = true;

        [SerializeField]
        [Tooltip("Vitesse de l'animation de compteur")]
        private float counterSpeed = 50f;

        [SerializeField]
        [Tooltip("Prefixe du texte (ex: 'Or: ')")]
        private string textPrefix = "";

        [SerializeField]
        [Tooltip("Suffixe du texte (ex: ' pieces')")]
        private string textSuffix = "";

        private int currentDisplayedGold;
        private int targetGold;

        private void Update()
        {
            if (useCounterAnimation)
            {
                AnimateCounter();
            }
        }

        public void UpdateGold(int goldAmount)
        {
            targetGold = goldAmount;

            if (!useCounterAnimation)
            {
                currentDisplayedGold = goldAmount;
                UpdateGoldText();
            }
        }

        private void AnimateCounter()
        {
            if (currentDisplayedGold == targetGold) return;

            int difference = Mathf.Abs(targetGold - currentDisplayedGold);
            int step = Mathf.CeilToInt(counterSpeed * Time.deltaTime);

            if (currentDisplayedGold < targetGold)
            {
                currentDisplayedGold += Mathf.Min(step, difference);
            }
            else if (currentDisplayedGold > targetGold)
            {
                currentDisplayedGold -= Mathf.Min(step, difference);
            }

            UpdateGoldText();
        }

        private void UpdateGoldText()
        {
            if (goldText != null)
            {
                goldText.text = $"{textPrefix}{currentDisplayedGold:N0}{textSuffix}";
            }
        }

        public void Initialize(int goldAmount)
        {
            currentDisplayedGold = goldAmount;
            targetGold = goldAmount;
            UpdateGoldText();
        }

        public void SetGoldImmediate(int goldAmount)
        {
            currentDisplayedGold = goldAmount;
            targetGold = goldAmount;
            UpdateGoldText();
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }
        
        public void SetCounterSpeed(float speed)
        {
            counterSpeed = Mathf.Max(0f, speed);
        }
    }
}