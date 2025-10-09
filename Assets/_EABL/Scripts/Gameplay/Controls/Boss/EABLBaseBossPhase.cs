using System;
using System.Collections.Generic;
using UnityEngine;
using EABL.Core;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    // Base class for all boss phases.
    // Handles the timing and order of actions in a phase.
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

        // Called every frame to execute the next action in the sequence.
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
                    _currentActionIndex = _loopActions ? 0 : OrderedActions.Count - 1;
                }
            }
        }
    }
}