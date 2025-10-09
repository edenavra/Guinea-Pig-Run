using System;
using System.Collections.Generic;
using UnityEngine;
using EABL.Core;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public abstract class EABLBaseBossPhase : IEABLBossPhase
    {
        protected readonly string PhaseName;
        private float _timer = 0f;
        private readonly float _interval;
        private int _currentActionIndex = 0;

        protected readonly List<Action> OrderedActions = new();
        private readonly bool _loopActions;

        protected EABLBaseBossPhase(string phaseName, float interval = 1f, bool loopActions = true)
        {
            this.PhaseName = phaseName;
            this._interval = interval;
            this._loopActions = loopActions;
        }

        public void Tick(float deltaTime)
        {
            if (OrderedActions.Count == 0) return;

            _timer += deltaTime;

            if (_timer >= _interval)
            {
                OrderedActions[_currentActionIndex]?.Invoke();
                EABLDebug.Log($"[BossPhase] {PhaseName}: Executed action #{_currentActionIndex}");

                _timer = 0f;

                _currentActionIndex++;

                if (_currentActionIndex >= OrderedActions.Count)
                {
                    if (_loopActions)
                        _currentActionIndex = 0;
                    else
                        _currentActionIndex = OrderedActions.Count - 1; // Stay on last
                }
            }
        }
    }
}