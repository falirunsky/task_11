using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using task_11.Models;
using task_11.Services;

namespace task_11.ViewModels
{
    // [MVVM — ViewModel экрана «Список контактов»]
    // Зарегистрирован как Transient: новый экземпляр при каждой навигации на экран.
    // Содержит всю логику управления контактами: добавление, удаление, валидация.
    public class ContactsListViewModel : ViewModelBase
    {
        // IDialogService внедряется через конструктор (Dependency Injection)
        private readonly IDialogService _dialogService;

        // Регулярное выражение для валидации телефонного номера:
        // допускает форматы: +7XXXXXXXXXX, 8XXXXXXXXXX, XXXXXXXXXX (10 цифр)
        private static readonly Regex PhoneRegex =
            new(@"^(\+7\d{10}|8\d{10}|\d{10})$", RegexOptions.Compiled);

        private string _newName = string.Empty;
        private string _newPhone = string.Empty;
        private Contact? _selectedContact;

        public ContactsListViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;

            // ObservableCollection автоматически уведомляет UI об изменениях списка
            Contacts = new ObservableCollection<Contact>();

            // AddCommand — без параметра: читает NewName и NewPhone из свойств
            AddCommand = new RelayCommand(_ => AddContact());

            // DeleteCommand — с параметром: принимает Contact из DataGrid/ListView
            DeleteCommand = new RelayCommand(
                param => DeleteContact(param as Contact),
                param => param is Contact);
        }

        // Список контактов — привязывается к DataGrid в ContactsListView.xaml
        public ObservableCollection<Contact> Contacts { get; }

        // Поле ввода имени нового контакта
        public string NewName
        {
            get => _newName;
            set { _newName = value; OnPropertyChanged(); }
        }

        // Поле ввода номера телефона нового контакта
        public string NewPhone
        {
            get => _newPhone;
            set { _newPhone = value; OnPropertyChanged(); }
        }

        // Выбранный в DataGrid контакт (для удаления через кнопку в строке)
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set { _selectedContact = value; OnPropertyChanged(); }
        }

        // Команда добавления контакта (без параметра)
        public ICommand AddCommand { get; }

        // Команда удаления контакта (с параметром — объект Contact)
        public ICommand DeleteCommand { get; }

        // --- Логика добавления ---
        private void AddContact()
        {
            // Валидация: имя не может быть пустым
            if (string.IsNullOrWhiteSpace(NewName))
            {
                _dialogService.ShowError("Имя контакта не может быть пустым.");
                return;
            }

            // Валидация: формат номера телефона
            if (!PhoneRegex.IsMatch(NewPhone))
            {
                _dialogService.ShowError(
                    "Неверный формат номера телефона.\n" +
                    "Допустимые форматы: +7XXXXXXXXXX, 8XXXXXXXXXX или 10 цифр.");
                return;
            }

            // Проверка дубликата по номеру телефона
            if (Contacts.Any(c => c.Phone == NewPhone))
            {
                _dialogService.ShowWarning(
                    $"Контакт с номером {NewPhone} уже существует в телефонной книге.");
                return;
            }

            // Добавление контакта в коллекцию
            Contacts.Add(new Contact { Name = NewName, Phone = NewPhone });
            _dialogService.ShowInfo($"Контакт «{NewName}» успешно добавлен.");

            // Сброс полей ввода
            NewName = string.Empty;
            NewPhone = string.Empty;
        }

        // --- Логика удаления ---
        private void DeleteContact(Contact? contact)
        {
            if (contact == null) return;

            // Запрос подтверждения перед удалением
            if (_dialogService.ShowConfirmation(
                    $"Вы уверены, что хотите удалить контакт «{contact.Name}»?"))
            {
                Contacts.Remove(contact);
            }
        }
    }
}
