using Microsoft.AspNetCore.Mvc;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;

    public BooksController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var books = _db.Books.ToList();
        return Ok(books);
    }

    [HttpPost("Add")]
    public IActionResult Add([FromQuery] string title, [FromQuery] string author)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return BadRequest("Название не может быть пустым");
        }

        var book = new Book { Title = title, Author = author };
        _db.Books.Add(book);
        _db.SaveChanges();
        return Ok("Книга добавлена");
    }

    [HttpPut("Update/{id}")]
    public IActionResult Update(int id, [FromQuery] string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return BadRequest("Название не может быть пустым");
        }

        var book = _db.Books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            return NotFound("Книга не найдена");
        }

        book.Title = title;
        _db.SaveChanges();
        return Ok("Книга обновлена");
    }

    [HttpDelete("Delete/{id}")]
    public IActionResult Delete(int id)
    {
        var book = _db.Books.Find(id);
        if (book == null)
        {
            return NotFound("Книга не найдена");
        }

        _db.Books.Remove(book);
        _db.SaveChanges();
        return Ok("Книга удалена");
    }
}