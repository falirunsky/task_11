using System.Windows.Input;
using task_11.Services;

namespace task_11.ViewModels
{
    // [MVVM — Shell ViewModel]
    // Зарегистрирован как Singleton: живёт всё время работы приложения.
    //
    // Является «оболочкой» (Shell) — хранит ссылку на текущий активный экран
    // в свойстве CurrentViewModel. MainWindow.xaml привязывает ContentControl
    // именно к этому свойству. Смена CurrentViewModel = смена экрана.
    //
    // Команды меню делегируют навигацию в INavigationService, не зная ничего о View.
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private object? _currentViewModel;

        // Внедрение зависимости: INavigationService приходит из DI-контейнера
        public MainWindowViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            // Команды пунктов меню
            NavigateToContactsCommand = new RelayCommand(
                _ => _navigationService.NavigateTo<ContactsListViewModel>());

            NavigateToAboutCommand = new RelayCommand(
                _ => _navigationService.NavigateTo<AboutViewModel>());
        }

        // Текущая отображаемая ViewModel.
        // ContentControl в MainWindow.xaml привязан к этому свойству.
        // WPF находит нужный UserControl через DataTemplate, определённый в App.xaml.
        public object? CurrentViewModel
        {
            get => _currentViewModel;
            set { _currentViewModel = value; OnPropertyChanged(); }
        }

        // Навигация на экран «Список контактов»
        public ICommand NavigateToContactsCommand { get; }

        // Навигация на экран «О программе»
        public ICommand NavigateToAboutCommand { get; }
    }
}
