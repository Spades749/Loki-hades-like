using _Scripts.Audio.AudioManager;
using _Scripts.Audio.MusicManager;
using _Scripts.Audio.SFXManager;
using _Scripts.Core.GameState;
using _Scripts.Core.SceneManagement;
using _Scripts.Player.Stats;
using _Scripts.Progression.Upgrades;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Scripts.Core.Bootstrap
{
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
            ConfigureApplication();
            InitializeCoreSystems();
        }

        private void Start()
        {
            LoadFirstScene();
        }
        
        private void ConfigureApplication()
        {
            Application.targetFrameRate = 240;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            QualitySettings.vSyncCount = 1;

            Log("Application configuree");
        }
        
        private void InitializeCoreSystems()
        {
            Log("Debut de l'initialisation des systemes...");
            
            InitializeGameStateManager();
            InitializeSceneLoader();
            InitializeAudioManager();
            InitializeSaveManager();
            InitializeProgressionManagers();

            Log("Tous les systemes sont initialises");
        }
        
        private void InitializeGameStateManager()
        {
            GameObject gameStateObj = new GameObject("GameStateManager");
            gameStateObj.AddComponent<GameStateManager>();
            DontDestroyOnLoad(gameStateObj);

            GameStateManager.Instance.ChangeState(GameStateType.Bootstrap);

            Log("GameStateManager initialise");
        }

        private void InitializeSceneLoader()
        {
            GameObject sceneLoaderObj = new GameObject("SceneLoader");
            sceneLoaderObj.AddComponent<SceneLoader>();
            DontDestroyOnLoad(sceneLoaderObj);

            Log("SceneLoader initialise");
        }
        
        private void InitializeAudioManager()
        {
            GameObject audioManagerObj = new GameObject("AudioManager");
            audioManagerObj.AddComponent<AudioManager>();
            DontDestroyOnLoad(audioManagerObj);

            GameObject musicManagerObj = new GameObject("MusicManager");
            musicManagerObj.AddComponent<MusicManager>();
            DontDestroyOnLoad(musicManagerObj);

            GameObject sfxManagerObj = new GameObject("SFXManager");
            sfxManagerObj.AddComponent<SFXManager>();
            DontDestroyOnLoad(sfxManagerObj);

            Log("Systeme audio initialise");
        }
        
        private void InitializeSaveManager()
        {
            GameObject saveManagerObj = new GameObject("SaveManager");
            var saveManager = saveManagerObj.AddComponent<SaveSystem.SaveManager.SaveManager>();
            
            saveManager.AssignReferences(
                Resources.Load<PlayerStatsData>("PlayerStats"),
                Resources.Load<UpgradeDataCollection>("AllUpgrades")
            );
    
            DontDestroyOnLoad(saveManagerObj);
            Log("Systeme de sauvegarde initialise");
        }
        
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

        private void OnFirstSceneLoaded()
        {
            if (verboseLogging)
            {
                Debug.Log("[Bootstrap] Premiere scene chargee avec succes");
            }
            
            if (this != null && gameObject != null)
            {
                Destroy(gameObject);
            }
        }
        
        private void Log(string message)
        {
            if (verboseLogging)
            {
                Debug.Log($"[Bootstrap] {message}");
            }
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CheckBootstrap()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            
            if (activeScene.name != SceneName.Bootstrap.ToString())
            {
                Debug.LogWarning("Le jeu n'a pas demarre depuis la scene Bootstrap. " +
                               "Certains systemes peuvent ne pas etre initialises correctement.");
            }
        }
    }
}