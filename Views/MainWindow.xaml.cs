using System.Windows;

namespace task_11.Views
{
    // Code-behind для Shell-окна.
    // DataContext (MainWindowViewModel) внедряется снаружи — в App.xaml.cs.
    // Никакой логики здесь нет: всё управление через ViewModel.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}
