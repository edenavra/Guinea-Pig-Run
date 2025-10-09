using System;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    // Phase 2 – the boss walks to the barn, opens it, and spawns enemies.
    public class EABLBossPhaseTwo : EABLBaseBossPhase
    {
        public EABLBossPhaseTwo(Action walkToBarn, Action openBarn, Action spawnAnimals)
            : base("Phase 2", 1f, loopActions: false)
        {
            OrderedActions.Add(walkToBarn);
            OrderedActions.Add(openBarn);
            OrderedActions.Add(spawnAnimals);
        }
    }
}