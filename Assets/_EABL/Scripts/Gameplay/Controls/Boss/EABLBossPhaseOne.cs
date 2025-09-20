using System;
using _EABL.Scripts.Gameplay.Controls.Boss;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossPhaseOne : EABLBaseBossPhase, IEABLBossPhase
    {
        public EABLBossPhaseOne(Action stopMoving, Action shootCarrot) : base(1f)
        {
            actions.Add(stopMoving);
            actions.Add(shootCarrot);
        }

        public void Tick(float deltaTime) => TryDoAction(deltaTime);
    }
}