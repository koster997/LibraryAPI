using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CopiesController(AppDbContext db) => _db = db;

    private static CopyReadDto ToReadDto(Copy c) => new()
    {
        Id = c.Id,
        Location = c.Location,
        Book = new BookReadDto
        {
            Id = c.Book.Id,
            Title = c.Book.Title,
            Year = c.Book.Year,
            Author = new AuthorReadDto
            {
                Id = c.Book.Author.Id,
                FirstName = c.Book.Author.FirstName,
                LastName = c.Book.Author.LastName
            }
        }
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyReadDto>>> GetAll()
    {
        var copies = await _db.Copies
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .AsNoTracking()
            .ToListAsync();

        return Ok(copies.Select(ToReadDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CopyReadDto>> GetById(int id)
    {
        var copy = await _db.Copies
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (copy == null) return NotFound();

        return Ok(ToReadDto(copy));
    }

    [HttpPost]
    public async Task<ActionResult<CopyReadDto>> Create(CopyCreateDto dto)
    {
        var book = await _db.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == dto.BookId);

        if (book == null) return BadRequest();
        if (string.IsNullOrWhiteSpace(dto.Location)) return BadRequest();

        var copy = new Copy { BookId = book.Id, Location = dto.Location };
        _db.Copies.Add(copy);
        await _db.SaveChangesAsync();

        copy.Book = book;
        var readDto = ToReadDto(copy);

        return CreatedAtAction(nameof(GetById), new { id = copy.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CopyUpdateDto dto)
    {
        var copy = await _db.Copies.FindAsync(id);
        if (copy == null) return NotFound();

        if (string.IsNullOrWhiteSpace(dto.Location)) return BadRequest();

        var book = await _db.Books.FindAsync(dto.BookId);
        if (book == null) return BadRequest();

        copy.BookId = book.Id;
        copy.Location = dto.Location;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var copy = await _db.Copies.FindAsync(id);
        if (copy == null) return NotFound();

        _db.Copies.Remove(copy);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}