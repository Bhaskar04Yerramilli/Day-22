using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryDatabaseFirst.Models;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController : ControllerBase
{
    private readonly LibraryDbfirstContext _context;
    public AuthorsController(LibraryDbfirstContext context)
    {
        _context = context;
    }

    // GET: api/Author
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Author>>> GetAuthor()
    {
        return await _context.Authors.ToListAsync();
    }

    // GET: api/Author/5
    [HttpGet("{authorid}")]
    public async Task<ActionResult<Author>> GetAuthor(int authorid)
    {
        var author = await _context.Authors.FindAsync(authorid);

        if (author == null)
        {
            return NotFound();
        }

        return author;
    }

    // PUT: api/Author/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{authorid}")]
    public async Task<IActionResult> PutAuthor(int? authorid, Author author)
    {
        if (authorid != author.AuthorId)
        {
            return BadRequest();
        }

        _context.Entry(author).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AuthorExists(authorid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Author
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Author>> PostAuthor(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAuthor", new { authorid = author.AuthorId }, author);
    }

    // DELETE: api/Author/5
    [HttpDelete("{authorid}")]
    public async Task<IActionResult> DeleteAuthor(int? authorid)
    {
        var author = await _context.Authors.FindAsync(authorid);
        if (author == null)
        {
            return NotFound();
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AuthorExists(int? authorid)
    {
        return _context.Authors.Any(e => e.AuthorId == authorid);
    }
}
