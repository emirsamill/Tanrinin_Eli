using UnityEngine;

namespace TanrininEli.Core.Health
{
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly Vector2 SourcePosition;
        public readonly GameObject Instigator;
        public readonly float KnockbackForce;

        public DamageInfo(float amount, Vector2 sourcePosition, GameObject instigator = null, float knockbackForce = 0f)
        {
            Amount = amount;
            SourcePosition = sourcePosition;
            Instigator = instigator;
            KnockbackForce = knockbackForce;
        }
    }
}
