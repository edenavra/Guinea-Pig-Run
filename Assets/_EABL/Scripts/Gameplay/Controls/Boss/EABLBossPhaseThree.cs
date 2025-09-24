using System;
using _EABL.Scripts.Gameplay.Controls.Boss;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossPhaseThree : EABLBaseBossPhase, IEABLBossPhase
    {
        public EABLBossPhaseThree(Action stopSpawnLoop, Action followPlayer) : base(0.5f)
        {
            actions.Add(stopSpawnLoop);
            actions.Add(followPlayer);
        }

        public void Tick(float deltaTime) => TryDoAction(deltaTime);
    }
}