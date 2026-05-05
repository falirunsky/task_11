using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace task_11.ViewModels
{
    // [MVVM — базовый класс ViewModel]
    // Реализует INotifyPropertyChanged, чтобы WPF-привязки реагировали
    // на изменения свойств. Все ViewModel наследуют от этого класса.
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Вспомогательный метод — уведомляет UI об изменении свойства.
        // [CallerMemberName] позволяет не передавать имя свойства вручную.
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
