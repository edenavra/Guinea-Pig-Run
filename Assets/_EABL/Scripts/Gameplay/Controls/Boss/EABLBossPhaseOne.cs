using System;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    // Phase 1 – the boss stays still and shoots carrots at the player.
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