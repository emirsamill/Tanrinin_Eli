using TanrininEli.Core.Identifiers;
using UnityEngine;

namespace TanrininEli.Enemy.Data
{
    /// <summary>
    /// ERD Varligi: ENEMY_DEFINITION.
    /// Düşman FSM esik degerlerini ve istatistiklerini tutan ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Enemy_New", menuName = "Tanrinin Eli/Enemy/Enemy Config")]
    public sealed class EnemyConfigSO : ScriptableObject, IIdentifiable
    {
        [Header("Kimlik (PK)")]
        [SerializeField] private string enemyId = "enemy_steppe_raider";
        [SerializeField] private string displayName = "Bozkir Akincisi";

        [Header("Can ve Hareket")]
        [SerializeField, Min(1f)] private float maxHealth = 80f;
        [SerializeField, Min(0.2f)] private float patrolSpeed = 2.0f;
        [SerializeField, Min(0.2f)] private float chaseSpeed = 3.8f;
        [SerializeField, Min(0.05f)] private float waypointTolerance = 0.25f;
        [SerializeField, Min(0f)] private float waypointWaitTime = 1.5f;

        [Header("Algi ve Takip (Histerezisli)")]
        [SerializeField, Min(0.5f)] private float detectionRadius = 6.5f;
        [SerializeField, Min(1f)] private float loseTargetRadius = 10.5f;
        [SerializeField, Min(0f)] private float loseTargetGraceTime = 2.5f;

        [Header("Saldiri (Windup -> Strike -> Recovery)")]
        [SerializeField, Min(0.3f)] private float attackRange = 1.7f;
        [SerializeField, Min(0.4f)] private float attackExitRange = 2.2f;
        [SerializeField, Min(0.2f)] private float attackHitRadius = 0.9f;
        [SerializeField, Min(0.05f)] private float attackWindupDuration = 0.4f;
        [SerializeField, Min(0.05f)] private float attackRecoveryDuration = 0.45f;
        [SerializeField, Min(0.1f)] private float attackCooldown = 1.4f;
        [SerializeField, Min(1f)] private float attackDamage = 16f;
        [SerializeField, Min(0f)] private float attackKnockback = 3.5f;

        [Header("Ganimet (FK)")]
        [SerializeField] private LootTableSO lootTable;

        public string Id => enemyId;
        public string EnemyId => enemyId;
        public string DisplayName => displayName;
        public float MaxHealth => maxHealth;
        public float PatrolSpeed => patrolSpeed;
        public float ChaseSpeed => chaseSpeed;
        public float WaypointTolerance => waypointTolerance;
        public float WaypointWaitTime => waypointWaitTime;
        public float DetectionRadius => detectionRadius;
        public float LoseTargetRadius => loseTargetRadius;
        public float LoseTargetGraceTime => loseTargetGraceTime;
        public float AttackRange => attackRange;
        public float AttackExitRange => attackExitRange;
        public float AttackHitRadius => attackHitRadius;
        public float AttackWindupDuration => attackWindupDuration;
        public float AttackRecoveryDuration => attackRecoveryDuration;
        public float AttackCooldown => attackCooldown;
        public float AttackDamage => attackDamage;
        public float AttackKnockback => attackKnockback;
        public LootTableSO LootTable => lootTable;

        public void ConfigureForTest(
            string id = "enemy_steppe_wolf",
            float hp = 50f,
            float detectRadius = 6f,
            float loseRadius = 10f,
            float graceTime = 2f,
            float atkRange = 1.5f,
            float atkExitRange = 2.0f,
            float windup = 0.25f,
            float recovery = 0.35f,
            float cooldown = 1.0f,
            float waitTime = 1.0f)
        {
            enemyId = id;
            maxHealth = Mathf.Max(1f, hp);
            detectionRadius = detectRadius;
            loseTargetRadius = Mathf.Max(detectRadius + 0.5f, loseRadius);
            loseTargetGraceTime = graceTime;
            attackRange = atkRange;
            attackExitRange = Mathf.Max(atkRange + 0.2f, atkExitRange);
            attackWindupDuration = windup;
            attackRecoveryDuration = recovery;
            attackCooldown = cooldown;
            waypointWaitTime = waitTime;
        }

        private void OnValidate()
        {
            if (loseTargetRadius <= detectionRadius)
            {
                loseTargetRadius = detectionRadius + 1.5f;
            }

            if (attackExitRange <= attackRange)
            {
                attackExitRange = attackRange + 0.5f;
            }

            if (!CanonicalIdValidator.IsValid(enemyId, "enemy_"))
            {
                Debug.LogWarning($"[EnemyConfigSO] '{name}' gecersiz kanonik enemyId iceriyor: '{enemyId}' (beklenen: enemy_*).", this);
            }
        }
    }
}
