using System.Collections;
using UnityEngine;

namespace _Scripts.Audio.MusicManager
{
    public class MusicManager : MonoBehaviour
    {
        public static MusicManager Instance { get; private set; }

        [Header("Audio Source")]
        [SerializeField]
        [Tooltip("AudioSource pour la musique")]
        private AudioSource musicSource;

        [Header("Fade Settings")]
        [SerializeField]
        [Tooltip("Duree du fade in/out (secondes)")]
        private float fadeDuration = 1f;

        private Coroutine fadeCoroutine;
        private AudioClip currentClip;
        
        public bool IsPlaying => musicSource != null && musicSource.isPlaying;
        public AudioClip CurrentClip => currentClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeMusicSource();
        }

        private void InitializeMusicSource()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }

            musicSource.loop = true;
            musicSource.playOnAwake = false;

            Debug.Log("Music Manager initialise");
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (clip == null)
            {
                Debug.LogWarning("AudioClip null dans PlayMusic");
                return;
            }

            StopCurrentFade();

            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.volume = 1f;
            musicSource.Play();

            currentClip = clip;

            Debug.Log($"Musique jouee: {clip.name}");
        }
        
        public void PlayMusicWithFadeIn(AudioClip clip, bool loop = true, float? customFadeDuration = null)
        {
            if (clip == null)
            {
                Debug.LogWarning("AudioClip null dans PlayMusicWithFadeIn");
                return;
            }

            float duration = customFadeDuration ?? fadeDuration;

            StopCurrentFade();
            fadeCoroutine = StartCoroutine(FadeInCoroutine(clip, loop, duration));
        }
        
        public void CrossfadeToMusic(AudioClip newClip, bool loop = true, float? customFadeDuration = null)
        {
            if (newClip == null)
            {
                Debug.LogWarning("AudioClip null dans CrossfadeToMusic");
                return;
            }

            float duration = customFadeDuration ?? fadeDuration;

            StopCurrentFade();
            fadeCoroutine = StartCoroutine(CrossfadeCoroutine(newClip, loop, duration));
        }
        
        public void StopMusicWithFadeOut(float? customFadeDuration = null)
        {
            float duration = customFadeDuration ?? fadeDuration;

            StopCurrentFade();
            fadeCoroutine = StartCoroutine(FadeOutCoroutine(duration));
        }

        public void StopMusic()
        {
            StopCurrentFade();

            if (musicSource != null)
            {
                musicSource.Stop();
            }

            currentClip = null;

            Debug.Log("Musique arretee");
        }
        
        public void PauseMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Pause();
                Debug.Log("Musique en pause");
            }
        }

        public void ResumeMusic()
        {
            if (musicSource != null && !musicSource.isPlaying)
            {
                musicSource.UnPause();
                Debug.Log("Musique reprise");
            }
        }

        #region Fade Coroutines
        
        private IEnumerator FadeInCoroutine(AudioClip clip, bool loop, float duration)
        {
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.volume = 0f;
            musicSource.Play();

            currentClip = clip;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0f, 1f, elapsed / duration);
                yield return null;
            }

            musicSource.volume = 1f;
            fadeCoroutine = null;

            Debug.Log($"Fade in complete: {clip.name}");
        }
        
        private IEnumerator FadeOutCoroutine(float duration)
        {
            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
                yield return null;
            }

            musicSource.volume = 0f;
            musicSource.Stop();
            currentClip = null;
            fadeCoroutine = null;

            Debug.Log("Fade out complete");
        }

        private IEnumerator CrossfadeCoroutine(AudioClip newClip, bool loop, float duration)
        {
            float halfDuration = duration / 2f;
            
            if (musicSource.isPlaying)
            {
                yield return FadeOutCoroutine(halfDuration);
            }
            
            yield return FadeInCoroutine(newClip, loop, halfDuration);

            Debug.Log($"Crossfade complete vers: {newClip.name}");
        }

        #endregion
        
        private void StopCurrentFade()
        {
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
                fadeCoroutine = null;
            }
        }
        
        public void SetVolume(float volume)
        {
            if (musicSource != null)
            {
                musicSource.volume = Mathf.Clamp01(volume);
            }
        }
    }
}