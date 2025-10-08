using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
    public class EABLHealth
    {
        public Action<float, float> OnDamageAction; 
        public Action<float, float> OnHealAction;
        public Action OnDeathAction;
        public Action OnHealthInitialized;
            
        private float _maxHealth = 100;
        private float _currentHealth = 100;
        
        
        private readonly Dictionary<float, List<EABLHealthAction>> _onHpReached = new();
        
        public void InitializeHealth(int i)
        {
            _currentHealth = _maxHealth = i;
            OnHealthInitialized?.Invoke();
        }
        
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
        
        public void AddHPAction(float amount, EABLHealthAction action)
        {
            if (!_onHpReached.TryGetValue(amount, out var list))
            {
                list = new List<EABLHealthAction>();
                _onHpReached[amount] = list;
            }

            list.Add(action);
        }
        
        private void TryInvokeReachedAction()
        {
            var keys = _onHpReached.Keys.ToList();

            for (int i = 0; i < keys.Count; i++)
            {
                var hp = keys[i];
                
                if (_currentHealth <= hp)
                {
                    for (var index = 0; index < _onHpReached[hp].Count; index++)
                    {
                        var action = _onHpReached[hp][index];
                        action.Invoke();

                        if (action.IsOnce)
                        {
                            _onHpReached[hp].Remove(action);
                        }
                    }

                    if (!_onHpReached[hp].Any())
                    {
                        _onHpReached.Remove(hp);
                    }
                }
            }
        }

        public float GetHP() => _currentHealth;
        public float GetPercentage() => _currentHealth / _maxHealth;
        
    }

    public struct EABLHealthAction : IEquatable<EABLHealthAction>
    {
        public readonly Action Callback;
        public readonly bool IsOnce;
        public EABLHealthAction(Action callback, bool isOnce = true)
        {
            Callback = callback;
            IsOnce = isOnce;
        }
        public void Invoke() => Callback?.Invoke();

        public bool Equals(EABLHealthAction other)
            => Callback == other.Callback && IsOnce == other.IsOnce;

        public override bool Equals(object obj)
            => obj is EABLHealthAction other && Equals(other);

        public override int GetHashCode()
            => HashCode.Combine(Callback, IsOnce);
    }
} 
    
