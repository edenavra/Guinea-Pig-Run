namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    /// <summary>
    /// Interface for boss behavior phases. Each phase should implement its own Tick logic.
    /// </summary>
    public interface IEABLBossPhase
    {
        /// <summary>
        /// Called every frame to update phase behavior.
        /// </summary>
        void Tick(float deltaTime);
    }
}