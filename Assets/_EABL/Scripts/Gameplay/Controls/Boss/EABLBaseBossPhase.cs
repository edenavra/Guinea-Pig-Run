using System;
using System.Collections.Generic;
using UnityEngine;
using EABL.Core;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public abstract class EABLBaseBossPhase : IEABLBossPhase
    {
        protected readonly string phaseName;
        private float timer = 0f;
        private readonly float interval;
        private int currentActionIndex = 0;

        protected readonly List<Action> orderedActions = new();
        private readonly bool loopActions;

        protected EABLBaseBossPhase(string phaseName, float interval = 1f, bool loopActions = true)
        {
            this.phaseName = phaseName;
            this.interval = interval;
            this.loopActions = loopActions;
        }

        public void Tick(float deltaTime)
        {
            if (orderedActions.Count == 0) return;

            timer += deltaTime;

            if (timer >= interval)
            {
                orderedActions[currentActionIndex]?.Invoke();
                EABLDebug.Log($"[BossPhase] {phaseName}: Executed action #{currentActionIndex}");

                timer = 0f;

                currentActionIndex++;

                if (currentActionIndex >= orderedActions.Count)
                {
                    if (loopActions)
                        currentActionIndex = 0;
                    else
                        currentActionIndex = orderedActions.Count - 1; // Stay on last
                }
            }
        }
    }
}