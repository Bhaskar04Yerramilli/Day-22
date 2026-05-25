using LibraryCodeFirst.Data;
using LibraryCodeFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryCodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public GenresController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetGenres()
        {
            return Ok(await _context.Genres.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddGenre(Genre genre)
        {
            _context.Genres.Add(genre);

            await _context.SaveChangesAsync();

            return Ok(genre);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGenre(int id, Genre updatedGenre)
        {
            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
                return NotFound();

            genre.GenreName = updatedGenre.GenreName;

            await _context.SaveChangesAsync();

            return Ok(genre);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
                return NotFound();

            _context.Genres.Remove(genre);

            await _context.SaveChangesAsync();

            return Ok("Genre Deleted");
        }
    }
}