namespace TestTabs.Core
{
    /// <summary>
    /// Описывает вкладку, которая реагирует на вход пользователя и выход с экрана.
    /// </summary>
    public interface IActivatableTab
    {
        void Enter();
        void Exit();
    }
}
