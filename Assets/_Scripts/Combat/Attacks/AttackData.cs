using UnityEngine;

namespace Loki.Combat.Attacks
{
    public enum AttackType
    {
        Physical,
        Magical
    }

    [CreateAssetMenu(fileName = "NewAttack", menuName = "Loki/Combat/Attack Data")]
    public class AttackData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField]
        [Tooltip("Nom de l'attaque")]
        private string attackName = "Nouvelle Attaque";

        [SerializeField]
        [Tooltip("Type d'attaque (physique ou magique)")]
        private AttackType attackType = AttackType.Physical;

        [Header("Stats")]
        [SerializeField]
        [Tooltip("Multiplicateur de degats (1 = degats normaux)")]
        private float damageMultiplier = 1f;

        [SerializeField]
        [Tooltip("Cooldown de l'attaque en secondes")]
        private float cooldown = 0.5f;

        [Header("Range")]
        [SerializeField]
        [Tooltip("Portee de l'attaque")]
        private float range = 2f;

        [SerializeField]
        [Tooltip("Angle du cone d'attaque (360 = attaque circulaire)")]
        private float attackAngle = 60f;

        [Header("Animation")]
        [SerializeField]
        [Tooltip("Nom du trigger d'animation")]
        private string animationTrigger = "Attack";

        [SerializeField]
        [Tooltip("Duree de l'animation d'attaque")]
        private float animationDuration = 0.3f;

        [Header("VFX")]
        [SerializeField]
        [Tooltip("Prefab d'effet visuel de l'attaque")]
        private GameObject vfxPrefab;

        [SerializeField]
        [Tooltip("Offset de position du VFX par rapport a l'attaquant")]
        private Vector3 vfxOffset = Vector3.forward;

        [Header("SFX")]
        [SerializeField]
        [Tooltip("Son de l'attaque")]
        private AudioClip attackSound;
        
        public string AttackName => attackName;
        public AttackType Type => attackType;
        public float DamageMultiplier => damageMultiplier;
        public float Cooldown => cooldown;
        public float Range => range;
        public float AttackAngle => attackAngle;
        public string AnimationTrigger => animationTrigger;
        public float AnimationDuration => animationDuration;
        public GameObject VfxPrefab => vfxPrefab;
        public Vector3 VfxOffset => vfxOffset;
        public AudioClip AttackSound => attackSound;
        
        public float CalculateDamage(float baseAttack, float targetDefense)
        {
            float rawDamage = baseAttack * damageMultiplier;
            return Loki.Player.Stats.DamageCalculator.ApplyDefense(rawDamage, targetDefense);
        }
    }
}