using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using task_11.Services;
using task_11.ViewModels;
using task_11.Views;

namespace task_11
{
    // [Точка входа приложения]
    // StartupUri убран из App.xaml — главное окно создаётся здесь,
    // после полной настройки IoC-контейнера.
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // --- Настройка DI-контейнера ---
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            // Получаем MainWindowViewModel из контейнера (она Singleton)
            var mainVm = _serviceProvider.GetRequiredService<MainWindowViewModel>();

            // Получаем главное окно и устанавливаем DataContext
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.DataContext = mainVm;

            // Начальная навигация: открываем экран списка контактов
            var navService = _serviceProvider.GetRequiredService<INavigationService>();
            navService.NavigateTo<ContactsListViewModel>();

            // Запускаем приложение
            mainWindow.Show();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // --- Сервисы ---

            // DialogService — Transient: без состояния, новый экземпляр не затратен.
            // Время жизни: создаётся заново при каждом запросе из контейнера.
            services.AddTransient<IDialogService, DialogService>();

            // NavigationService — Singleton: должен сохранять один IServiceProvider
            // на протяжении всей жизни приложения. Создаётся один раз.
            services.AddSingleton<INavigationService, NavigationService>();

            // --- ViewModel ---

            // MainWindowViewModel — Singleton: оболочка приложения, одна на всё время работы.
            // Хранит CurrentViewModel — текущий активный экран.
            services.AddSingleton<MainWindowViewModel>();

            // ContactsListViewModel — Transient: пересоздаётся при каждой навигации.
            // Гарантирует чистое состояние при каждом переходе на экран.
            services.AddTransient<ContactsListViewModel>();

            // AboutViewModel — Transient: простой экран, пересоздание не затратно.
            services.AddTransient<AboutViewModel>();

            // --- View ---

            // MainWindow — Singleton: одно окно-оболочка на всё время работы приложения.
            services.AddSingleton<MainWindow>();
        }
    }
}
