namespace task_11.Models
{
    // [MVVM — Model]
    // Представляет данные одного контакта телефонной книги.
    // Чистая модель данных без какой-либо логики представления.
    public class Contact
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
