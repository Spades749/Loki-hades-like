using UnityEngine;

namespace _Scripts.Core.Events
{
    [CreateAssetMenu(fileName = "NewIntEvent", menuName = "Loki/Events/Int Event")]
    public class IntGameEvent : GameEvent<int> { }
    
    [CreateAssetMenu(fileName = "NewFloatEvent", menuName = "Loki/Events/Float Event")]
    public class FloatGameEvent : GameEvent<float> { }
    
    [CreateAssetMenu(fileName = "NewStringEvent", menuName = "Loki/Events/String Event")]
    public class StringGameEvent : GameEvent<string> { }
}