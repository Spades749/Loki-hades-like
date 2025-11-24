using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Loki.Core.Events;
using Loki.Core.GameState;

namespace Loki.Core.SceneManagement
{
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        [Header("Events")]
        [SerializeField]
        [Tooltip("Declenche quand le chargement commence")]
        private GameEvent onSceneLoadStart;

        [SerializeField]
        [Tooltip("Declenche quand le chargement se termine")]
        private GameEvent onSceneLoadComplete;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Delai minimum d'affichage de l'ecran de chargement (secondes)")]
        private float minimumLoadingTime = 1f;
        
        public float LoadingProgress { get; private set; }
        
        public bool IsLoading { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        public void LoadScene(SceneName sceneName, GameStateType newGameState, Action onComplete = null)
        {
            if (IsLoading)
            {
                Debug.LogWarning("Un chargement est deja en cours");
                return;
            }

            StartCoroutine(LoadSceneAsync(sceneName, newGameState, onComplete));
        }
        
        private IEnumerator LoadSceneAsync(SceneName sceneName, GameStateType newGameState, Action onComplete)
        {
            IsLoading = true;
            LoadingProgress = 0f;
            
            GameStateManager.Instance?.ChangeState(GameStateType.Loading);
            
            onSceneLoadStart?.Raise();
            float startTime = Time.realtimeSinceStartup;
            
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName.ToString());
            asyncLoad.allowSceneActivation = false;
            
            while (!asyncLoad.isDone)
            {
                LoadingProgress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                
                if (asyncLoad.progress >= 0.9f)
                {
                    float elapsedTime = Time.realtimeSinceStartup - startTime;
                    if (elapsedTime >= minimumLoadingTime)
                    {
                        LoadingProgress = 1f;
                        asyncLoad.allowSceneActivation = true;
                    }
                }

                yield return null;
            }
            
            GameStateManager.Instance?.ChangeState(newGameState);
            
            onSceneLoadComplete?.Raise();
            
            onComplete?.Invoke();

            IsLoading = false;
            LoadingProgress = 0f;

            Debug.Log($"Scene {sceneName} chargee avec succes");
        }
        
        public void ReloadCurrentScene()
        {
            string currentSceneName = SceneManager.GetActiveScene().name;
            
            if (Enum.TryParse(currentSceneName, out SceneName sceneName))
            {
                LoadScene(sceneName, GameStateManager.Instance.CurrentStateType);
            }
            else
            {
                Debug.LogError($"Impossible de recharger la scene: {currentSceneName}");
            }
        }
    }
}