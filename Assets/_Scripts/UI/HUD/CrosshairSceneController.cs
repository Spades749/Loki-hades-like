using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Scripts.UI.HUD
{
    public class CrosshairSceneController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        private string[] hiddenInScenes = { "Hub_Midgard_Skined", "MainMenu" };

        [Header("References")]
        [SerializeField]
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