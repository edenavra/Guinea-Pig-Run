using System;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossPhaseThree : EABLBaseBossPhase
    {
        public EABLBossPhaseThree(Action stopSpawnLoop, Action followPlayer)
            : base("Phase 3", 0.5f, loopActions: true)
        {
            orderedActions.Add(stopSpawnLoop);
            orderedActions.Add(followPlayer);
        }
    }
}