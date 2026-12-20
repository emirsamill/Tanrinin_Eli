namespace TanrininEli.Core.FSM
{
    /// <summary>
    /// Sonlu Durum Makinesi (FSM) icindeki her durumun uyguladigi yasam dongusu sozlesmesi.
    /// </summary>
    public interface IState
    {
        string Name { get; }

        void OnEnter();
        void OnTick(float deltaTime);
        void OnFixedTick(float fixedDeltaTime);
        void OnExit();
    }
}
