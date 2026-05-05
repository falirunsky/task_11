namespace task_11.Services
{
    // [Service — интерфейс навигации]
    // Определяет контракт для навигации между экранами в подходе ViewModel-First.
    // ViewModel переключают экраны через этот интерфейс, не зная ничего о конкретных View.
    public interface INavigationService
    {
        // Переключиться на экран, соответствующий указанному типу ViewModel.
        // Нужная View определяется через DataTemplate в App.xaml.
        void NavigateTo<TViewModel>() where TViewModel : class;
    }
}
