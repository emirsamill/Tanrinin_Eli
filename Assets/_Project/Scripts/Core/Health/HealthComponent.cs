using System;
using UnityEngine;

namespace TanrininEli.Core.Health
{
    /// <summary>
    /// Oyuncu ve dusmanlar tarafindan paylasilan can ve hasar bileseni.
    /// </summary>
    public sealed class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        private float _currentHealth;
        private bool _isInitialized;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => _currentHealth;
        public bool IsAlive => _currentHealth > 0f;

        public event Action<float, float> HealthChanged;
        public event Action<DamageInfo> Damaged;
        public event Action Died;

        private void Awake()
        {
            if (!_isInitialized)
            {
                Initialize(maxHealth);
            }
        }

        public void Initialize(float initialMaxHealth, float? initialCurrentHealth = null)
        {
            maxHealth = Mathf.Max(1f, initialMaxHealth);
            _currentHealth = initialCurrentHealth.HasValue
                ? Mathf.Clamp(initialCurrentHealth.Value, 0f, maxHealth)
                : maxHealth;
            _isInitialized = true;

            HealthChanged?.Invoke(_currentHealth, maxHealth);
        }

        public void TakeDamage(in DamageInfo damage)
        {
            if (!_isInitialized)
            {
                Initialize(maxHealth);
            }

            if (!IsAlive || damage.Amount <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - damage.Amount);
            Damaged?.Invoke(damage);
            HealthChanged?.Invoke(_currentHealth, maxHealth);

            if (_currentHealth <= 0f)
            {
                Died?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f)
            {
                return;
            }

            float previous = _currentHealth;
            _currentHealth = Mathf.Min(maxHealth, _currentHealth + amount);
            if (!Mathf.Approximately(previous, _currentHealth))
            {
                HealthChanged?.Invoke(_currentHealth, maxHealth);
            }
        }
    }
}
