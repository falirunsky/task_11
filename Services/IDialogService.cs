namespace task_11.Services
{
    // [Service — интерфейс]
    // Абстракция для вывода диалоговых окон. Позволяет ViewModel не зависеть
    // от конкретной реализации UI-диалогов (тестируемость, подменяемость).
    public interface IDialogService
    {
        // Информационное сообщение
        void ShowInfo(string message);

        // Предупреждение (например, дубликат номера телефона)
        void ShowWarning(string message);

        // Сообщение об ошибке (например, ошибка валидации)
        void ShowError(string message);

        // Запрос подтверждения Да/Нет — возвращает true, если пользователь нажал «Да»
        bool ShowConfirmation(string message);
    }
}
