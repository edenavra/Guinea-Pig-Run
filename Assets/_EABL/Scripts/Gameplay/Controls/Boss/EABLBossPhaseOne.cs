using System;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossPhaseOne : EABLBaseBossPhase
    {
        public EABLBossPhaseOne(Action stopMoving, Action shootCarrot)
            : base("Phase 1", 1f, loopActions: true)
        {
            OrderedActions.Add(stopMoving);
            OrderedActions.Add(shootCarrot);
        }
    }
}