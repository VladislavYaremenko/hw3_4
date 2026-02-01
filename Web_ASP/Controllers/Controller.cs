using Microsoft.AspNetCore.Mvc;
using Web_ASP.Models;

namespace Web_ASP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Book> Books = new()
        {
            new Book(1, "Чистий код", 990, "Роберт Мартін", 2019),
            new Book(2, "Head First Python", 1450, "Пол Беррі", 2021),
            new Book(3, "Java для початківців", 542, "Олексій Васильєв", 2020)
        };
        [HttpGet]
        public IActionResult GetAll() => Ok(Books);
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);
            return book is null ? NotFound("Book not found") : Ok(book);
        }

        [HttpGet("search")]
        public IActionResult Search(string? title, string? author)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Query parameter 'title' is required");

            var query = Books.Where(b =>
                b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b =>
                    b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));

            return Ok(query.ToList());
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Author) ||
                book.Year < 1800)
            {
                return BadRequest("Invalid book data");
            }

            book.Id = Books.Max(b => b.Id) + 1;
            Books.Add(book);

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Book updated)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);
            if (book is null)
                return NotFound("Book not found");

            if (string.IsNullOrWhiteSpace(updated.Title) ||
                string.IsNullOrWhiteSpace(updated.Author) ||
                updated.Year < 1800)
            {
                return BadRequest("Invalid book data");
            }

            book.Title = updated.Title;
            book.Author = updated.Author;
            book.Price = updated.Price;
            book.Year = updated.Year;

            return Ok(book);
        }
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);
            if (book is null)
                return NotFound("Book not found");
            Books.Remove(book);
            return NoContent();
        }
    }
}
