namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    // Interface for all boss phases.
    // Each phase defines its own behavior that updates over time.
    public interface IEABLBossPhase
    {
        void Tick(float deltaTime);
    }
}