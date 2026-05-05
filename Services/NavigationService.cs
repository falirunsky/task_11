using Microsoft.Extensions.DependencyInjection;
using task_11.ViewModels;

namespace task_11.Services
{
    // [Service — реализация навигации, ViewModel-First]
    // Зарегистрирован как Singleton: один экземпляр на время жизни приложения.
    //
    // Подход ViewModel-First означает, что навигация управляется через ViewModel:
    //   1. NavigationService получает запрошенную ViewModel из DI-контейнера.
    //   2. Устанавливает её в свойство CurrentViewModel оболочки (MainWindowViewModel).
    //   3. WPF сам подбирает нужный UserControl через DataTemplate в App.xaml.
    //
    // Круговая зависимость решена "ленивым" разрешением MainWindowViewModel
    // непосредственно в момент навигации (не в конструкторе), что возможно
    // благодаря регистрации обоих классов как Singleton.
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;

        // Внедряется IServiceProvider для разрешения ViewModel по требованию
        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void NavigateTo<TViewModel>() where TViewModel : class
        {
            // Получаем Shell-ViewModel (она является Singleton, повторного создания не будет)
            var shell = _serviceProvider.GetRequiredService<MainWindowViewModel>();

            // Получаем нужную ViewModel экрана из контейнера
            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();

            // Устанавливаем её как текущий экран — ContentControl в MainWindow обновится автоматически
            shell.CurrentViewModel = viewModel;
        }
    }
}
