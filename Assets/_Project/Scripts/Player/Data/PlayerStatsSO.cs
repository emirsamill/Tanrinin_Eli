using UnityEngine;

namespace TanrininEli.Player.Data
{
    /// <summary>
    /// Oyuncunun hareket ve yakin dovus temel istatistiklerini tutan ScriptableObject.
    /// Hafta 3 LDD koridor ve arena olculeri bu degerleri referans alir.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_PlayerStats_Default", menuName = "Tanrinin Eli/Config/Player Stats")]
    public sealed class PlayerStatsSO : ScriptableObject
    {
        [Header("Hareket (Top-Down 2D)")]
        [SerializeField, Min(0.5f)] private float moveSpeed = 5.0f;
        [SerializeField, Min(0.5f)] private float sprintSpeed = 7.5f;
        [SerializeField, Min(1f)] private float acceleration = 35f;
        [SerializeField, Min(1f)] private float deceleration = 40f;

        [Header("Can ve Yakin Dovus")]
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField, Min(1f)] private float attackDamage = 20f;
        [SerializeField, Min(0.2f)] private float attackRange = 1.6f;
        [SerializeField, Min(0.2f)] private float attackRadius = 0.85f;
        [SerializeField, Min(0.05f)] private float attackCooldown = 0.45f;
        [SerializeField, Min(0f)] private float knockbackForce = 4.0f;

        public float MoveSpeed => moveSpeed;
        public float SprintSpeed => sprintSpeed;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float MaxHealth => maxHealth;
        public float AttackDamage => attackDamage;
        public float AttackRange => attackRange;
        public float AttackRadius => attackRadius;
        public float AttackCooldown => attackCooldown;
        public float KnockbackForce => knockbackForce;

        private void OnValidate()
        {
            if (sprintSpeed < moveSpeed)
            {
                sprintSpeed = moveSpeed;
            }
        }
    }
}
