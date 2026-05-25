using LibraryCodeFirst.Data;
using LibraryCodeFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryCodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public AuthorsController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        {
            return Ok(await _context.Authors.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddAuthor(Author author)
        {
            _context.Authors.Add(author);

            await _context.SaveChangesAsync();

            return Ok(author);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, Author updatedAuthor)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                return NotFound();

            author.Name = updatedAuthor.Name;
            author.Bio = updatedAuthor.Bio;

            await _context.SaveChangesAsync();

            return Ok(author);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                return NotFound();

            _context.Authors.Remove(author);

            await _context.SaveChangesAsync();

            return Ok("Author Deleted");
        }
    }
}