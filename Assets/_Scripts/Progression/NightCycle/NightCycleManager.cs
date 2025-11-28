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
        private IntGameEvent onNightStarted;

        [SerializeField]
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
            onNightCompleted?.Raise(currentNight);
            
            currentNight++;

            onNightStarted?.Raise(currentNight);
            OnNightChanged?.Invoke(currentNight);
        }
        
        public void SetNight(int nightNumber)
        {
            currentNight = Mathf.Max(1, nightNumber);
            OnNightChanged?.Invoke(currentNight);
        }
        
        public void ResetCycle()
        {
            SetNight(1);
        }
        
        public string GetNightDescription()
        {
            return $"Nuit {currentNight}";
        }
    }
}