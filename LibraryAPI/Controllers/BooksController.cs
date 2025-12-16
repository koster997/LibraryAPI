using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;

    public BooksController(AppDbContext db) => _db = db;

    private static BookReadDto ToReadDto(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Year = b.Year,
        Author = new AuthorReadDto
        {
            Id = b.Author.Id,
            FirstName = b.Author.FirstName,
            LastName = b.Author.LastName
        }
    };

    // GET /books[?authorId=]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookReadDto>>> GetAll([FromQuery] int? authorId)
    {
        var query = _db.Books
            .Include(b => b.Author)
            .AsNoTracking()
            .AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        var books = await query.ToListAsync();
        return Ok(books.Select(ToReadDto));
    }

    // GET /books/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookReadDto>> GetById(int id)
    {
        var book = await _db.Books
            .Include(b => b.Author)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null) return NotFound();

        return Ok(ToReadDto(book));
    }

    // POST /books
    [HttpPost]
    public async Task<ActionResult<BookReadDto>> Create(BookCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0)
            return BadRequest();

        var author = await _db.Authors.FindAsync(dto.AuthorId);
        if (author == null)
            return BadRequest(); // 400 dla złego authorId

        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            AuthorId = author.Id
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        book.Author = author;
        var readDto = ToReadDto(book);

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, readDto);
    }

    // PUT /books/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookUpdateDto dto)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();

        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0)
            return BadRequest();

        var author = await _db.Authors.FindAsync(dto.AuthorId);
        if (author == null)
            return BadRequest(); // 400 dla złego authorId

        book.Title = dto.Title;
        book.Year = dto.Year;
        book.AuthorId = author.Id;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /books/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}