using System;
using _EABL.Scripts.Gameplay.Controls.Boss;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossPhaseTwo: EABLBaseBossPhase, IEABLBossPhase
    {
        public EABLBossPhaseTwo(Action walkToBarn, Action openBarn, Action spawnAnimals) : base(1f)
        {
            actions.Add(walkToBarn);
            actions.Add(openBarn);
            actions.Add(spawnAnimals);
        }

    public void Tick(float deltaTime) => TryDoAction(deltaTime);
    }
}