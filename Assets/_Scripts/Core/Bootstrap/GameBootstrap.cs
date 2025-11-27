using UnityEngine;
using UnityEngine.SceneManagement;
using Loki.Core.GameState;
using Loki.Core.SceneManagement;

namespace Loki.Core.Bootstrap
{
    /// <summary>
    /// Point d'entree du jeu. Initialise tous les systemes essentiels.
    /// Doit etre dans une scene Bootstrap qui se charge en premier.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        [Tooltip("Scene a charger apres l'initialisation")]
        private SceneName firstSceneToLoad = SceneName.MainMenu;

        [SerializeField]
        [Tooltip("Active les logs de debug detailles")]
        private bool verboseLogging = true;

        private void Awake()
        {
            // Configuration de base
            ConfigureApplication();

            // Initialisation des managers essentiels
            InitializeCoreSystems();
        }

        private void Start()
        {
            // Charge la premiere scene
            LoadFirstScene();
        }

        /// <summary>
        /// Configure les parametres de base de l'application
        /// </summary>
        private void ConfigureApplication()
        {
            // Framerate cible
            Application.targetFrameRate = 60;

            // Ne pas mettre en veille
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            // Configuration de la qualite
            QualitySettings.vSyncCount = 1; // VSync active

            Log("Application configuree");
        }

        /// <summary>
        /// Initialise tous les systemes core du jeu
        /// </summary>
        private void InitializeCoreSystems()
        {
            Log("Debut de l'initialisation des systemes...");

            // 1. Game State Manager
            InitializeGameStateManager();

            // 2. Scene Loader
            InitializeSceneLoader();

            // 3. Audio Manager
            InitializeAudioManager();

            // 4. Save Manager
            InitializeSaveManager();

            // 5. Progression Managers
            InitializeProgressionManagers();

            // 6. Input Manager (deja gere par Unity Input System)

            Log("Tous les systemes sont initialises");
        }

        /// <summary>
        /// Initialise le GameStateManager
        /// </summary>
        private void InitializeGameStateManager()
        {
            GameObject gameStateObj = new GameObject("GameStateManager");
            gameStateObj.AddComponent<GameStateManager>();
            DontDestroyOnLoad(gameStateObj);

            GameStateManager.Instance.ChangeState(GameStateType.Bootstrap);

            Log("GameStateManager initialise");
        }

        /// <summary>
        /// Initialise le SceneLoader
        /// </summary>
        private void InitializeSceneLoader()
        {
            GameObject sceneLoaderObj = new GameObject("SceneLoader");
            sceneLoaderObj.AddComponent<SceneLoader>();
            DontDestroyOnLoad(sceneLoaderObj);

            Log("SceneLoader initialise");
        }

        /// <summary>
        /// Initialise le systeme audio
        /// </summary>
        private void InitializeAudioManager()
        {
            GameObject audioManagerObj = new GameObject("AudioManager");
            audioManagerObj.AddComponent<Audio.Manager.AudioManager>();
            DontDestroyOnLoad(audioManagerObj);

            GameObject musicManagerObj = new GameObject("MusicManager");
            musicManagerObj.AddComponent<Audio.Music.MusicManager>();
            DontDestroyOnLoad(musicManagerObj);

            GameObject sfxManagerObj = new GameObject("SFXManager");
            sfxManagerObj.AddComponent<Audio.SFX.SFXManager>();
            DontDestroyOnLoad(sfxManagerObj);

            Log("Systeme audio initialise");
        }

        /// <summary>
        /// Initialise le systeme de sauvegarde
        /// </summary>
        private void InitializeSaveManager()
        {
            GameObject saveManagerObj = new GameObject("SaveManager");
            saveManagerObj.AddComponent<SaveSystem.SaveManager.SaveManager>();
            DontDestroyOnLoad(saveManagerObj);

            Log("Systeme de sauvegarde initialise");
        }

        /// <summary>
        /// Initialise les managers de progression
        /// </summary>
        private void InitializeProgressionManagers()
        {
            GameObject goldManagerObj = new GameObject("GoldManager");
            goldManagerObj.AddComponent<Progression.Currency.GoldManager>();
            DontDestroyOnLoad(goldManagerObj);

            GameObject nightManagerObj = new GameObject("NightCycleManager");
            nightManagerObj.AddComponent<Progression.NightCycle.NightCycleManager>();
            DontDestroyOnLoad(nightManagerObj);

            GameObject upgradeManagerObj = new GameObject("UpgradeManager");
            upgradeManagerObj.AddComponent<Progression.Upgrades.UpgradeManager>();
            DontDestroyOnLoad(upgradeManagerObj);

            Log("Managers de progression initialises");
        }

        /// <summary>
        /// Charge la premiere scene du jeu
        /// </summary>
        private void LoadFirstScene()
        {
            Log($"Chargement de la scene: {firstSceneToLoad}");

            GameStateType targetState = firstSceneToLoad switch
            {
                SceneName.MainMenu => GameStateType.MainMenu,
                SceneName.Hub_Midgard_Skined => GameStateType.Hub,
                SceneName.CombatArena_Skined => GameStateType.Combat,
                _ => GameStateType.MainMenu
            };

            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(firstSceneToLoad, targetState, OnFirstSceneLoaded);
            }
            else
            {
                Debug.LogError("SceneLoader non initialise");
            }
        }

        /// <summary>
        /// Callback quand la premiere scene est chargee
        /// </summary>
        private void OnFirstSceneLoaded()
        {
            // Logs AVANT de toucher a gameObject
            if (verboseLogging)
            {
                Debug.Log("[Bootstrap] Premiere scene chargee avec succes");
            }

            // Detruit le GameObject Bootstrap car il n'est plus necessaire
            if (this != null && gameObject != null)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Log conditionnel base sur verboseLogging
        /// </summary>
        private void Log(string message)
        {
            if (verboseLogging)
            {
                Debug.Log($"[Bootstrap] {message}");
            }
        }

        /// <summary>
        /// Verifie si le Bootstrap a deja ete execute
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CheckBootstrap()
        {
            // Verifie si on est dans la scene Bootstrap
            Scene activeScene = SceneManager.GetActiveScene();
            
            if (activeScene.name != SceneName.Bootstrap.ToString())
            {
                Debug.LogWarning("Le jeu n'a pas demarre depuis la scene Bootstrap. " +
                               "Certains systemes peuvent ne pas etre initialises correctement.");
            }
        }
    }
}