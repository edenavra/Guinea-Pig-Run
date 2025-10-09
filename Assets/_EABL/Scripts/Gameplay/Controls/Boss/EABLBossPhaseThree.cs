using System;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    // Phase 3 – the boss stops spawning enemies and starts chasing the player.
    public class EABLBossPhaseThree : EABLBaseBossPhase
    {
        public EABLBossPhaseThree(Action stopSpawnLoop, Action followPlayer)
            : base("Phase 3", 0.5f, loopActions: true)
        {
            OrderedActions.Add(stopSpawnLoop);
            OrderedActions.Add(followPlayer);
        }
    }
}