namespace task_11.ViewModels
{
    // [MVVM — ViewModel экрана «О программе»]
    // Зарегистрирован как Transient: новый экземпляр при каждой навигации.
    // Простой экран только с информационными данными — логики нет.
    public class AboutViewModel : ViewModelBase
    {
        public string AppName    => "Телефонная книга";
        public string Version    => "Версия 3.0";
        public string Description =>
            "Учебное приложение WPF, демонстрирующее архитектурный паттерн MVVM " +
            "с применением Dependency Injection и навигации ViewModel-First (Shell).";
        public string Author     => "Лабораторная работа №11";
        public string Technology => "WPF · .NET 8 · Microsoft.Extensions.DependencyInjection";
    }
}
