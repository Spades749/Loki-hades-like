using UnityEngine;
using UnityEngine.SceneManagement;

namespace Loki.UI.Crosshair
{
    public class CrosshairSceneController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        [Tooltip("Scenes ou le crosshair doit etre cache")]
        private string[] hiddenInScenes = { "Hub_Midgard_Skined", "MainMenu" };

        [Header("References")]
        [SerializeField]
        [Tooltip("Reference au GameObject du crosshair")]
        private GameObject crosshairObject;

        private void Start()
        {
            UpdateCrosshairVisibility();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            UpdateCrosshairVisibility();
        }

        private void UpdateCrosshairVisibility()
        {
            if (crosshairObject == null)
            {
                Debug.LogWarning("Crosshair object non assigne dans CrosshairSceneController");
                return;
            }

            string currentScene = SceneManager.GetActiveScene().name;
            bool shouldHide = System.Array.Exists(hiddenInScenes, s => s == currentScene);

            crosshairObject.SetActive(!shouldHide);

            Debug.Log($"Crosshair {(shouldHide ? "cache" : "affiche")} dans la scene {currentScene}");
        }

        public void ShowCrosshair()
        {
            if (crosshairObject != null)
            {
                crosshairObject.SetActive(true);
            }
        }
        
        public void HideCrosshair()
        {
            if (crosshairObject != null)
            {
                crosshairObject.SetActive(false);
            }
        }
    }
}