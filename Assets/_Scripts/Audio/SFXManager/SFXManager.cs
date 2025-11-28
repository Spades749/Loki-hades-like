using System.Collections.Generic;
using UnityEngine;

namespace _Scripts.Audio.SFXManager
{
    public class SFXManager : MonoBehaviour
    {
        public static SFXManager Instance { get; private set; }

        [Header("Pool Settings")]
        [SerializeField]
        [Tooltip("Nombre initial d'AudioSources dans le pool")]
        private int initialPoolSize = 10;

        [SerializeField]
        [Tooltip("Prefab d'AudioSource (optionnel)")]
        private GameObject audioSourcePrefab;

        private Queue<AudioSource> audioSourcePool;
        private List<AudioSource> activeAudioSources;
        private Transform poolParent;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializePool();
        }

        private void InitializePool()
        {
            audioSourcePool = new Queue<AudioSource>();
            activeAudioSources = new List<AudioSource>();

            poolParent = new GameObject("SFX_Pool").transform;
            poolParent.SetParent(transform);
            
            for (int i = 0; i < initialPoolSize; i++)
            {
                CreateAudioSource();
            }

            Debug.Log($"SFX Manager initialise avec {initialPoolSize} AudioSources");
        }
        
        private AudioSource CreateAudioSource()
        {
            GameObject sourceObj;

            if (audioSourcePrefab != null)
            {
                sourceObj = Instantiate(audioSourcePrefab, poolParent);
            }
            else
            {
                sourceObj = new GameObject("SFX_AudioSource");
                sourceObj.transform.SetParent(poolParent);
                sourceObj.AddComponent<AudioSource>();
            }

            AudioSource source = sourceObj.GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;

            audioSourcePool.Enqueue(source);

            return source;
        }
        
        private AudioSource GetAudioSource()
        {
            AudioSource source;

            if (audioSourcePool.Count > 0)
            {
                source = audioSourcePool.Dequeue();
            }
            else
            {
                Debug.LogWarning("Pool d'AudioSources vide, creation d'une nouvelle source");
                source = CreateAudioSource();
                source = audioSourcePool.Dequeue();
            }

            source.gameObject.SetActive(true);
            activeAudioSources.Add(source);

            return source;
        }
        
        private void ReturnAudioSource(AudioSource source)
        {
            if (source == null) return;

            source.Stop();
            source.clip = null;
            source.gameObject.SetActive(false);

            activeAudioSources.Remove(source);
            audioSourcePool.Enqueue(source);
        }
        
        public void PlaySound(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f)
        {
            if (clip == null)
            {
                Debug.LogWarning("AudioClip null dans PlaySound");
                return;
            }

            AudioSource source = GetAudioSource();
            source.transform.position = position;
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.spatialBlend = 1f; // Son 3D
            source.Play();
            
            StartCoroutine(ReturnAfterDelay(source, clip.length / pitch));
        }
        
        public void PlaySound2D(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null)
            {
                Debug.LogWarning("AudioClip null dans PlaySound2D");
                return;
            }

            AudioSource source = GetAudioSource();
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.spatialBlend = 0f; // Son 2D
            source.Play();
            
            StartCoroutine(ReturnAfterDelay(source, clip.length / pitch));
        }
        
        public void PlayRandomSound(AudioClip[] clips, Vector3 position, float volume = 1f, float pitch = 1f)
        {
            if (clips == null || clips.Length == 0)
            {
                Debug.LogWarning("Liste de clips vide dans PlayRandomSound");
                return;
            }

            AudioClip randomClip = clips[Random.Range(0, clips.Length)];
            PlaySound(randomClip, position, volume, pitch);
        }
        
        public void PlaySoundWithRandomPitch(AudioClip clip, Vector3 position, float volume = 1f, 
                                             float minPitch = 0.9f, float maxPitch = 1.1f)
        {
            float randomPitch = Random.Range(minPitch, maxPitch);
            PlaySound(clip, position, volume, randomPitch);
        }
        
        private System.Collections.IEnumerator ReturnAfterDelay(AudioSource source, float delay)
        {
            yield return new WaitForSeconds(delay);
            ReturnAudioSource(source);
        }
        
        public void StopAllSounds()
        {
            foreach (AudioSource source in activeAudioSources.ToArray())
            {
                ReturnAudioSource(source);
            }

            Debug.Log("Tous les effets sonores arretes");
        }
        
        public int GetActiveSourceCount()
        {
            return activeAudioSources.Count;
        }
        
        public int GetPooledSourceCount()
        {
            return audioSourcePool.Count;
        }

        private void Update()
        {
            for (int i = activeAudioSources.Count - 1; i >= 0; i--)
            {
                AudioSource source = activeAudioSources[i];
                if (source != null && !source.isPlaying)
                {
                    ReturnAudioSource(source);
                }
            }
        }
    }
}