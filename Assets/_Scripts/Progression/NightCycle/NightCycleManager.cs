using System;
using _Scripts.Core.Events;
using UnityEngine;

namespace _Scripts.Progression.NightCycle
{
    public class NightCycleManager : MonoBehaviour
    {
        public static NightCycleManager Instance { get; private set; }

        [Header("Events")]
        [SerializeField]
        [Tooltip("Declenche quand une nouvelle nuit commence")]
        private IntGameEvent onNightStarted;

        [SerializeField]
        [Tooltip("Declenche quand une nuit se termine")]
        private IntGameEvent onNightCompleted;

        private int currentNight = 1;
        
        public int CurrentNight => currentNight;
        
        public event Action<int> OnNightChanged;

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
        
        public void CompleteNight()
        {
            Debug.Log($"Nuit {currentNight} terminee");

            onNightCompleted?.Raise(currentNight);
            
            currentNight++;

            Debug.Log($"Nuit {currentNight} commence");

            onNightStarted?.Raise(currentNight);
            OnNightChanged?.Invoke(currentNight);
        }
        
        public void SetNight(int nightNumber)
        {
            currentNight = Mathf.Max(1, nightNumber);
            Debug.Log($"Nuit definie a {currentNight}");
            OnNightChanged?.Invoke(currentNight);
        }
        
        public void ResetCycle()
        {
            SetNight(1);
            Debug.Log("Cycle de nuit reinitialise");
        }
        
        public string GetNightDescription()
        {
            return $"Nuit {currentNight}";
        }
    }
}