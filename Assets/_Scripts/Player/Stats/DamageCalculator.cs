using UnityEngine;

namespace _Scripts.Player.Stats
{
    public static class DamageCalculator
    {
        public static float CalculateDamageReduction(float defense)
        {
            if (defense < 0f)
            {
                Debug.LogWarning("La defense ne peut pas etre negative");
                return 0f;
            }

            return defense / (100f + defense);
        }

        public static float ApplyDefense(float rawDamage, float defense)
        {
            if (rawDamage < 0f)
            {
                Debug.LogWarning("Les degats ne peuvent pas etre negatifs");
                return 0f;
            }

            float reduction = CalculateDamageReduction(defense);
            float finalDamage = rawDamage * (1f - reduction);

            return Mathf.Max(0f, finalDamage);
        }
        
        public static float CalculatePhysicalDamage(float physicalAttack, float targetDefense)
        {
            return ApplyDefense(physicalAttack, targetDefense);
        }

        public static float CalculateMagicalDamage(float magicalAttack, float targetDefense)
        {
            return ApplyDefense(magicalAttack, targetDefense);
        }
        
        public static float CalculateEffectiveHealth(float health, float defense)
        {
            float reduction = CalculateDamageReduction(defense);
            return health / (1f - reduction);
        }
        
        public static void LogDamageCalculation(float rawDamage, float defense)
        {
            float reduction = CalculateDamageReduction(defense);
            float finalDamage = ApplyDefense(rawDamage, defense);
            
            Debug.Log($"Calcul de degats :\n" +
                      $"Degats bruts : {rawDamage:F1}\n" +
                      $"Defense : {defense:F1}\n" +
                      $"Reduction : {reduction * 100f:F1}%\n" +
                      $"Degats finaux : {finalDamage:F1}");
        }
    }
}