using UnityEngine;

namespace _Scripts.Combat
{
    public enum AttackType
    {
        Physical,
        Magical
    }

    public enum AttackShape
    {
        Cone,
        Rectangle
    }

    [CreateAssetMenu(fileName = "New Attack Data", menuName = "Loki/Combat/Attack Data")]
    public class AttackData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField]
        private string attackName = "New Attack";

        [SerializeField]
        private AttackType type = AttackType.Physical;

        [Header("Damage")]
        [SerializeField]
        private float damageMultiplier = 1f;

        [Header("Cooldown")]
        [SerializeField]
        private float cooldown = 1f;

        [Header("Attack Shape")]
        [SerializeField]
        private AttackShape shape = AttackShape.Cone;

        [Header("Range - Cone")]
        [SerializeField]
        private float range = 3f;

        [SerializeField]
        private float attackAngle = 90f;

        [Header("Range - Rectangle")]
        [SerializeField]
        private float rectangleLength = 8f;

        [SerializeField]
        private float rectangleWidth = 2f;

        [Header("Animation")]
        [SerializeField]
        private string animationTrigger = "Attack";

        [SerializeField]
        private float animationDuration = 0.3f;

        [Header("Visual Effects")]
        [SerializeField]
        private GameObject vfxPrefab;

        [SerializeField]
        private Vector3 vfxOffset = Vector3.zero;

        [Header("Audio")]
        [SerializeField]
        private AudioClip attackSound;
        
        public string AttackName => attackName;
        public AttackType Type => type;
        public float DamageMultiplier => damageMultiplier;
        public float Cooldown => cooldown;
        public AttackShape Shape => shape;
        public float Range => range;
        public float AttackAngle => attackAngle;
        public float RectangleLength => rectangleLength;
        public float RectangleWidth => rectangleWidth;
        public string AnimationTrigger => animationTrigger;
        public float AnimationDuration => animationDuration;
        public GameObject VfxPrefab => vfxPrefab;
        public Vector3 VfxOffset => vfxOffset;
        public AudioClip AttackSound => attackSound;
        
        public float CalculateDamage(float attackStat, float critChance = 0f)
        {
            float baseDamage = attackStat * damageMultiplier;

            if (critChance > 0f && Random.value < critChance)
            {
                baseDamage *= 2f;
            }

            return baseDamage;
        }
    }
}