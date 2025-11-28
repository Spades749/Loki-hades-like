using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Loki.Audio.Manager;
using Loki.UI.MainMenu;

namespace Loki.UI.Menus
{
    public class OptionsMenu : MonoBehaviour
    {
        [Header("Audio Sliders")]
        [SerializeField]
        [Tooltip("Slider pour le volume master")]
        private Slider masterVolumeSlider;

        [SerializeField]
        [Tooltip("Slider pour le volume musique")]
        private Slider musicVolumeSlider;

        [SerializeField]
        [Tooltip("Slider pour le volume SFX")]
        private Slider sfxVolumeSlider;

        [SerializeField]
        [Tooltip("Slider pour le volume ambience")]
        private Slider ambienceVolumeSlider;

        [Header("Audio Labels")]
        [SerializeField]
        private TextMeshProUGUI masterVolumeLabel;

        [SerializeField]
        private TextMeshProUGUI musicVolumeLabel;

        [SerializeField]
        private TextMeshProUGUI sfxVolumeLabel;

        [SerializeField]
        private TextMeshProUGUI ambienceVolumeLabel;

        [Header("Buttons")]
        [SerializeField]
        private Button backButton;

        [SerializeField]
        private Button resetDefaultsButton;

        private void OnEnable()
        {
            LoadCurrentSettings();
            SetupListeners();
        }

        private void OnDisable()
        {
            RemoveListeners();
        }
        
        private void LoadCurrentSettings()
        {
            if (AudioManager.Instance == null) return;
            
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = AudioManager.Instance.GetMasterVolume();
                UpdateVolumeLabel(masterVolumeLabel, masterVolumeSlider.value);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.value = AudioManager.Instance.GetMusicVolume();
                UpdateVolumeLabel(musicVolumeLabel, musicVolumeSlider.value);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = AudioManager.Instance.GetSFXVolume();
                UpdateVolumeLabel(sfxVolumeLabel, sfxVolumeSlider.value);
            }

            if (ambienceVolumeSlider != null)
            {
                ambienceVolumeSlider.value = AudioManager.Instance.GetAmbienceVolume();
                UpdateVolumeLabel(ambienceVolumeLabel, ambienceVolumeSlider.value);
            }
        }
        
        private void SetupListeners()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }

            if (ambienceVolumeSlider != null)
            {
                ambienceVolumeSlider.onValueChanged.AddListener(OnAmbienceVolumeChanged);
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackClicked);
            }

            if (resetDefaultsButton != null)
            {
                resetDefaultsButton.onClick.AddListener(OnResetDefaultsClicked);
            }
        }
        
        private void RemoveListeners()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
            }

            if (ambienceVolumeSlider != null)
            {
                ambienceVolumeSlider.onValueChanged.RemoveListener(OnAmbienceVolumeChanged);
            }
        }

        #region Slider Callbacks
        
        private void OnMasterVolumeChanged(float value)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMasterVolume(value);
                UpdateVolumeLabel(masterVolumeLabel, value);
            }
        }
        
        private void OnMusicVolumeChanged(float value)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicVolume(value);
                UpdateVolumeLabel(musicVolumeLabel, value);
            }
        }
        
        private void OnSFXVolumeChanged(float value)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSFXVolume(value);
                UpdateVolumeLabel(sfxVolumeLabel, value);
            }
        }
        
        private void OnAmbienceVolumeChanged(float value)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetAmbienceVolume(value);
                UpdateVolumeLabel(ambienceVolumeLabel, value);
            }
        }

        #endregion

        #region Button Callbacks - PUBLIC pour Unity Events
        
        public void OnBackClicked()
        {
            gameObject.SetActive(false);
            
            var mainMenu = GetComponentInParent<MainMenuController>();
            if (mainMenu != null)
            {
                mainMenu.BackFromOptions();
            }

            var pauseMenu = GetComponentInParent<PauseMenu>();
            if (pauseMenu != null)
            {
                pauseMenu.CloseOptions();
            }
        }
        
        public void OnResetDefaultsClicked()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ResetToDefaults();
                LoadCurrentSettings();
            }
        }

        #endregion
        
        private void UpdateVolumeLabel(TextMeshProUGUI label, float value)
        {
            if (label != null)
            {
                label.text = $"{Mathf.RoundToInt(value * 100)}%";
            }
        }
    }
}