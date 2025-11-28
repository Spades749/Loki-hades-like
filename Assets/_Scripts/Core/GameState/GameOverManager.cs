using System.Collections;
using _Scripts.Core.GameState.UI_GameOver;
using _Scripts.Core.SceneManagement;
using _Scripts.Progression.Currency;
using UnityEngine;

namespace _Scripts.Core.GameState
{
    public class GameOverManager : MonoBehaviour
    {
        public static GameOverManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField]
        private GameObject victoryUI;

        [SerializeField]
        private GameObject defeatUI;

        [Header("Settings")]
        [SerializeField]
        private float returnToHubDelay = 3f;

        [SerializeField]
        private SceneName hubScene = SceneName.Hub_Midgard_Skined;

        [Header("Gold Reward")]
        [SerializeField]
        private int victoryGoldReward = 50;

        private bool isGameOver = false;
        private bool isReturningToHub = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            if (victoryUI != null) victoryUI.SetActive(false);
            if (defeatUI != null) defeatUI.SetActive(false);
        }

        public void TriggerVictory()
        {
            if (isGameOver) return;

            isGameOver = true;

            Debug.Log("VICTOIRE ! Retour au Hub dans " + returnToHubDelay + "s");
            
            if (GoldManager.Instance != null)
            {
                GoldManager.Instance.AddGold(victoryGoldReward);
                Debug.Log($"Or gagne: {victoryGoldReward}. Total: {GoldManager.Instance.CurrentGold}");
            }
            
            if (SaveSystem.SaveManager.SaveManager.Instance != null && 
                SaveSystem.SaveManager.SaveManager.Instance.HasActiveSave)
            {
                SaveSystem.SaveManager.SaveManager.Instance.SaveGame();
                Debug.Log("Progression sauvegardee apres victoire");
            }
            
            if (victoryUI != null)
            {
                victoryUI.SetActive(true);
                
                VictoryUI victoryScript = victoryUI.GetComponent<VictoryUI>();
                if (victoryScript != null)
                {
                    victoryScript.ShowVictory(victoryGoldReward);
                }
            }
            
            Time.timeScale = 0f;
            StartCoroutine(ReturnToHubAfterDelay());
        }

        public void TriggerDefeat()
        {
            if (isGameOver) return;

            isGameOver = true;

            Debug.Log("DEFAITE ! Retour au Hub dans " + returnToHubDelay + "s");
            
            if (SaveSystem.SaveManager.SaveManager.Instance != null && 
                SaveSystem.SaveManager.SaveManager.Instance.HasActiveSave)
            {
                SaveSystem.SaveManager.SaveManager.Instance.SaveGame();
                Debug.Log("Progression sauvegardee apres defaite");
            }
            
            if (defeatUI != null)
            {
                defeatUI.SetActive(true);
                
                DefeatUI defeatScript = defeatUI.GetComponent<DefeatUI>();
                if (defeatScript != null)
                {
                    defeatScript.ShowDefeat();
                }
            }
            
            Time.timeScale = 0f;
            StartCoroutine(ReturnToHubAfterDelay());
        }

        private IEnumerator ReturnToHubAfterDelay()
        {
            if (isReturningToHub)
            {
                Debug.LogWarning("Retour au Hub deja en cours");
                yield break;
            }

            isReturningToHub = true;
            
            yield return new WaitForSecondsRealtime(returnToHubDelay);
            ResumeGame();
            
            Debug.Log("Chargement du Hub...");
            
            if (SceneLoader.Instance != null)
            {
                float timeout = 5f;
                float elapsed = 0f;
                
                while (SceneLoader.Instance.IsLoading && elapsed < timeout)
                {
                    yield return new WaitForSecondsRealtime(0.1f);
                    elapsed += 0.1f;
                }
                
                if (SceneLoader.Instance.IsLoading)
                {
                    Debug.LogWarning("Timeout: Force reset de SceneLoader");
                    SceneLoader.Instance.ForceResetLoadingState();
                }
                
                SceneLoader.Instance.LoadScene(hubScene, GameStateType.Hub);
            }
            else
            {
                Debug.LogError("SceneLoader.Instance est null !");
            }

            isReturningToHub = false;
        }

        public void ResumeGame()
        {
            Time.timeScale = 1f;
        }

        private void OnDestroy()
        {
            ResumeGame();

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}