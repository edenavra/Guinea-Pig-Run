using System;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
    // Struct for storing a health-triggered callback.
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
        public bool Equals(EABLHealthAction other) => Callback == other.Callback && IsOnce == other.IsOnce;
        public override bool Equals(object obj) => obj is EABLHealthAction other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Callback, IsOnce);
    }
}