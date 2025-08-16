using _EABL.Scripts.Core.BaseMono;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public abstract class EABLBaseBossPhase : EABLBaseMono
    {
        private float timer = 0f;
        private readonly float interval;

        protected readonly List<Action> actions = new();

        protected EABLBaseBossPhase(float interval = 1f)
        {
            this.interval = interval;
        }

        protected void TryDoAction(float deltaTime)
        {
            timer += deltaTime;
            if (timer >= interval)
            {
                DoAction();
                timer = 0f;
            }
        }

        private void DoAction()
        {
            if (actions.Count == 0) return;
            int index = UnityEngine.Random.Range(0, actions.Count);
            actions[index]?.Invoke();
        }
    }
}