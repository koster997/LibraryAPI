using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthorsController(AppDbContext db) => _db = db;

    private static AuthorReadDto ToReadDto(Author a) => new()
    {
        Id = a.Id,
        FirstName = a.FirstName,
        LastName = a.LastName
    };

    // GET /authors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorReadDto>>> GetAll()
    {
        var authors = await _db.Authors.AsNoTracking().ToListAsync();
        return Ok(authors.Select(ToReadDto));
    }

    // GET /authors/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorReadDto>> GetById(int id)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null) return NotFound();

        return Ok(ToReadDto(author));
    }

    // POST /authors
    [HttpPost]
    public async Task<ActionResult<AuthorReadDto>> Create(AuthorCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) ||
            string.IsNullOrWhiteSpace(dto.LastName))
        {
            return BadRequest();
        }

        var author = new Author
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };
        _db.Authors.Add(author);
        await _db.SaveChangesAsync();

        var readDto = ToReadDto(author);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, readDto);
    }

    // PUT /authors/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorUpdateDto dto)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null) return NotFound();

        if (string.IsNullOrWhiteSpace(dto.FirstName) ||
            string.IsNullOrWhiteSpace(dto.LastName))
        {
            return BadRequest();
        }

        author.FirstName = dto.FirstName;
        author.LastName = dto.LastName;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /authors/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null) return NotFound();

        _db.Authors.Remove(author);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}