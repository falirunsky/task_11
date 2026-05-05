using System.Windows;

namespace task_11.Services
{
    // [Service — реализация]
    // Конкретная реализация IDialogService через стандартный MessageBox WPF.
    // Зарегистрирован как Transient: создаётся при каждом запросе из контейнера.
    // (Для данного сервиса Transient и Singleton ведут себя одинаково —
    //  у класса нет состояния, но Transient выбран для явной демонстрации времён жизни.)
    public class DialogService : IDialogService
    {
        public void ShowInfo(string message) =>
            MessageBox.Show(message, "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);

        public void ShowWarning(string message) =>
            MessageBox.Show(message, "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);

        public void ShowError(string message) =>
            MessageBox.Show(message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);

        public bool ShowConfirmation(string message) =>
            MessageBox.Show(message, "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}
