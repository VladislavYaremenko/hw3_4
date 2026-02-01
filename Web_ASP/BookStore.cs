namespace Web_ASP
{
    using Web_ASP.Models;
    public class BookStore
    {
        public static List<Book> Books { get; set; } = new List<Book>();
        public static List<Book> GetAllBook()
        {
            Books.Add(new Book(1, "Чистий код. Створення і рефакторинг за допомогою Agile", 990, "Роберт Сесіл Мартін ", 2019));
            Books.Add(new Book(2, "Head First. Python", 1450, "Пол Беррі", 2021));
            Books.Add(new Book(3, "Програмування мовою Java", 542, "Олексій Васильєв", 2020));
            return Books;
        }
    }
}
