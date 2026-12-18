namespace F1DriverSystem.Shared
{
    /// <summary>
    /// Базовый интерфейс представления в паттерне MVP.
    /// </summary>
    public interface IView
    {
        /// <summary>Отображает информационное сообщение пользователю.</summary>
        void ShowMessage(string message);

        /// <summary>Отображает сообщение об ошибке.</summary>
        void ShowError(string message);
    }
}
