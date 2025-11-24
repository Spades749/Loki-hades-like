using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

namespace Loki.Audio.Manager
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Mixer")]
        [SerializeField]
        [Tooltip("Audio Mixer principal")]
        private AudioMixer mainMixer;

        [Header("Mixer Groups")]
        [SerializeField]
        [Tooltip("Groupe Master")]
        private string masterVolumeParameter = "MasterVolume";

        [SerializeField]
        [Tooltip("Groupe Music")]
        private string musicVolumeParameter = "MusicVolume";

        [SerializeField]
        [Tooltip("Groupe SFX")]
        private string sfxVolumeParameter = "SFXVolume";

        [SerializeField]
        [Tooltip("Groupe Ambience")]
        private string ambienceVolumeParameter = "AmbienceVolume";

        [Header("Default Volumes")]
        [SerializeField]
        [Range(0f, 1f)]
        private float defaultMasterVolume = 0.8f;

        [SerializeField]
        [Range(0f, 1f)]
        private float defaultMusicVolume = 0.7f;

        [SerializeField]
        [Range(0f, 1f)]
        private float defaultSFXVolume = 0.8f;

        [SerializeField]
        [Range(0f, 1f)]
        private float defaultAmbienceVolume = 0.5f;
        
        private const string MASTER_VOLUME_KEY = "Audio_MasterVolume";
        private const string MUSIC_VOLUME_KEY = "Audio_MusicVolume";
        private const string SFX_VOLUME_KEY = "Audio_SFXVolume";
        private const string AMBIENCE_VOLUME_KEY = "Audio_AmbienceVolume";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAudio();
        }

        private void InitializeAudio()
        {
            if (mainMixer == null)
            {
                Debug.LogError("Audio Mixer non assigne dans AudioManager");
                return;
            }
            
            LoadVolumeSettings();

            Debug.Log("Audio Manager initialise");
        }

        private void LoadVolumeSettings()
        {
            float masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, defaultMasterVolume);
            float musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, defaultMusicVolume);
            float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, defaultSFXVolume);
            float ambienceVolume = PlayerPrefs.GetFloat(AMBIENCE_VOLUME_KEY, defaultAmbienceVolume);

            SetMasterVolume(masterVolume);
            SetMusicVolume(musicVolume);
            SetSFXVolume(sfxVolume);
            SetAmbienceVolume(ambienceVolume);
        }
        
        private void SaveVolumeSettings()
        {
            PlayerPrefs.Save();
        }

        #region Volume Controls
        
        public void SetMasterVolume(float volume)
        {
            float dbValue = VolumeToDecibels(volume);
            mainMixer.SetFloat(masterVolumeParameter, dbValue);
            PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, volume);
        }
        
        public void SetMusicVolume(float volume)
        {
            float dbValue = VolumeToDecibels(volume);
            mainMixer.SetFloat(musicVolumeParameter, dbValue);
            PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, volume);
        }
        
        public void SetSFXVolume(float volume)
        {
            float dbValue = VolumeToDecibels(volume);
            mainMixer.SetFloat(sfxVolumeParameter, dbValue);
            PlayerPrefs.SetFloat(SFX_VOLUME_KEY, volume);
        }
        
        public void SetAmbienceVolume(float volume)
        {
            float dbValue = VolumeToDecibels(volume);
            mainMixer.SetFloat(ambienceVolumeParameter, dbValue);
            PlayerPrefs.SetFloat(AMBIENCE_VOLUME_KEY, volume);
        }
        
        public float GetMasterVolume()
        {
            return PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, defaultMasterVolume);
        }
        
        public float GetMusicVolume()
        {
            return PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, defaultMusicVolume);
        }
        
        public float GetSFXVolume()
        {
            return PlayerPrefs.GetFloat(SFX_VOLUME_KEY, defaultSFXVolume);
        }
        
        public float GetAmbienceVolume()
        {
            return PlayerPrefs.GetFloat(AMBIENCE_VOLUME_KEY, defaultAmbienceVolume);
        }

        #endregion

        #region Utility Methods

        private float VolumeToDecibels(float volume)
        {
            volume = Mathf.Clamp(volume, 0.0001f, 1f);
            return Mathf.Log10(volume) * 20f;
        }
        
        public void MuteAll()
        {
            SetMasterVolume(0f);
        }
        
        public void UnmuteAll()
        {
            LoadVolumeSettings();
        }
        
        public void ResetToDefaults()
        {
            SetMasterVolume(defaultMasterVolume);
            SetMusicVolume(defaultMusicVolume);
            SetSFXVolume(defaultSFXVolume);
            SetAmbienceVolume(defaultAmbienceVolume);
            SaveVolumeSettings();

            Debug.Log("Volumes reinitialises aux valeurs par defaut");
        }

        #endregion

        private void OnApplicationQuit()
        {
            SaveVolumeSettings();
        }

        private void OnDestroy()
        {
            SaveVolumeSettings();
        }
    }
}