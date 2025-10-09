using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
    // Manages health values, damage, healing, and events.
    public class EABLHealth
    {
        public Action<float, float> OnDamageAction;
        public Action<float, float> OnHealAction;
        public Action OnDeathAction;
        public Action OnHealthInitialized;

        private float _maxHealth = 100;
        private float _currentHealth = 100;

        private readonly Dictionary<float, List<EABLHealthAction>> _onHpReached = new();

        // Sets starting health and triggers initialization event.
        public void InitializeHealth(int i)
        {
            _currentHealth = _maxHealth = i;
            OnHealthInitialized?.Invoke();
        }

        // Reduces HP and triggers damage or death events.
        public void ReduceLife(float amount)
        {
            if (_currentHealth <= 0f) return;

            _currentHealth -= amount;
            _currentHealth = Mathf.Max(_currentHealth, 0f);
            OnDamageAction?.Invoke(amount, _currentHealth);

            if (_currentHealth <= 0f)
                OnDeathAction?.Invoke();

            TryInvokeReachedAction();
        }

        // Adds a custom callback when HP reaches a certain value.
        public void AddHPAction(float amount, EABLHealthAction action)
        {
            if (!_onHpReached.TryGetValue(amount, out var list))
            {
                list = new List<EABLHealthAction>();
                _onHpReached[amount] = list;
            }
            list.Add(action);
        }

        // Invokes registered HP-based actions when thresholds are reached.
        private void TryInvokeReachedAction()
        {
            var keys = _onHpReached.Keys.ToList();

            for (int i = 0; i < keys.Count; i++)
            {
                var hp = keys[i];
                if (_currentHealth <= hp)
                {
                    foreach (var action in _onHpReached[hp].ToList())
                    {
                        action.Invoke();
                        if (action.IsOnce)
                            _onHpReached[hp].Remove(action);
                    }

                    if (!_onHpReached[hp].Any())
                        _onHpReached.Remove(hp);
                }
            }
        }

        public float GetHP() => _currentHealth;
        public float GetPercentage() => _currentHealth / _maxHealth;
    }
}
