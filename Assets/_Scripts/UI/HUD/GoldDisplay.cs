using TMPro;
using UnityEngine;

namespace _Scripts.UI.HUD
{
    public class GoldDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        private TextMeshProUGUI goldText;

        [SerializeField]
        private UnityEngine.UI.Image goldIcon;

        [Header("Animation")]
        [SerializeField]
        private bool useCounterAnimation = true;

        [SerializeField]
        private float counterSpeed = 50f;

        [SerializeField]
        private string textPrefix = "";

        [SerializeField]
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