namespace Web_ASP.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = String.Empty;
        public decimal Price { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }


        public Book(int id, string title, decimal price, string author, int year)
        {
            Id = id;
            Title = title;
            Price = price;
            Author = author;
            Year = year;
        }
    }
}
