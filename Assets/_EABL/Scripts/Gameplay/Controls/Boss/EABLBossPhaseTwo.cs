using System;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossPhaseTwo : EABLBaseBossPhase
    {
        public EABLBossPhaseTwo(Action walkToBarn, Action openBarn, Action spawnAnimals)
            : base("Phase 2", 1f, loopActions: false) 
        {
            orderedActions.Add(walkToBarn);
            orderedActions.Add(openBarn);
            orderedActions.Add(spawnAnimals);
        }
    }
}