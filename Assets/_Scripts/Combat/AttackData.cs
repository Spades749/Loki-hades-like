using UnityEngine;

namespace Loki.Combat.Attacks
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
        [Tooltip("Nom de l'attaque")]
        private string attackName = "New Attack";

        [SerializeField]
        [Tooltip("Type d'attaque (physique ou magique)")]
        private AttackType type = AttackType.Physical;

        [Header("Damage")]
        [SerializeField]
        [Tooltip("Multiplicateur de degats (base = stat d'attaque)")]
        private float damageMultiplier = 1f;

        [Header("Cooldown")]
        [SerializeField]
        [Tooltip("Temps de recharge entre deux attaques")]
        private float cooldown = 1f;

        [Header("Attack Shape")]
        [SerializeField]
        [Tooltip("Forme de la zone d'attaque")]
        private AttackShape shape = AttackShape.Cone;

        [Header("Range - Cone")]
        [SerializeField]
        [Tooltip("Portee de l'attaque (pour cone)")]
        private float range = 3f;

        [SerializeField]
        [Tooltip("Angle du cone d'attaque (pour cone)")]
        private float attackAngle = 90f;

        [Header("Range - Rectangle")]
        [SerializeField]
        [Tooltip("Longueur du rectangle (pour rayon)")]
        private float rectangleLength = 8f;

        [SerializeField]
        [Tooltip("Largeur du rectangle (pour rayon)")]
        private float rectangleWidth = 2f;

        [Header("Animation")]
        [SerializeField]
        [Tooltip("Nom du trigger d'animation")]
        private string animationTrigger = "Attack";

        [SerializeField]
        [Tooltip("Duree de l'animation")]
        private float animationDuration = 0.3f;

        [Header("Visual Effects")]
        [SerializeField]
        [Tooltip("Prefab de VFX a instancier")]
        private GameObject vfxPrefab;

        [SerializeField]
        [Tooltip("Offset du VFX par rapport a l'attaquant")]
        private Vector3 vfxOffset = Vector3.zero;

        [Header("Audio")]
        [SerializeField]
        [Tooltip("Son de l'attaque")]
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