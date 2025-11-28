using UnityEngine;
using UnityEngine.Events;

namespace _Scripts.Core.Events
{
    public class GameEventListener : MonoBehaviour, IGameEventListener
    {
        [Header("Event Configuration")]
        [SerializeField]
        [Tooltip("L'evenement a ecouter")]
        private GameEvent gameEvent;

        [Header("Response")]
        [SerializeField]
        [Tooltip("Reponse a executer quand l'evenement est declenche")]
        private UnityEvent response;

        private void OnEnable()
        {
            if (gameEvent != null)
            {
                gameEvent.RegisterListener(this);
            }
        }

        private void OnDisable()
        {
            if (gameEvent != null)
            {
                gameEvent.UnregisterListener(this);
            }
        }
        
        public void OnEventRaised()
        {
            response?.Invoke();
        }
    }
}