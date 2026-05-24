using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bibliotekaAPI.Data;
using bibliotekaAPI.Models;
using bibliotekaAPI.DTOs;

namespace bibliotekaAPI.Controllers
{
    [Route("authors")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowAuthor>>> GetAuthors()
        {
            return await _context.Authors
                .Select(a => new ShowAuthor { Id = a.Id, first_name = a.first_name, last_name = a.last_name })
                .ToListAsync();
        }

        // GET: api/Authors/5
        [HttpGet("{id:regex(^[[0-9]]{{1,9}}$)}")]
        public async Task<ActionResult<ShowAuthor>> GetAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
            {
                return NotFound();
            }

            return new ShowAuthor { Id = author.Id, first_name = author.first_name, last_name = author.last_name };
        }

        // PUT: api/Authors/5
        [HttpPut("{id:regex(^[[0-9]]{{1,9}}$)}")]
        public async Task<IActionResult> PutAuthor(int id, CreateAuthor inputAuthor)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
            {
                return NotFound();
            }

            author.first_name = inputAuthor.first_name;
            author.last_name = inputAuthor.last_name;

            _context.Entry(author).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST: api/Authors
        [HttpPost]
        public async Task<ActionResult<ShowAuthor>> PostAuthor(CreateAuthor inputAuthor)
        {
            var author = new Author
            {
                first_name = inputAuthor.first_name,
                last_name = inputAuthor.last_name
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            var showAuthor = new ShowAuthor { Id = author.Id, first_name = author.first_name, last_name = author.last_name };

            return CreatedAtAction("GetAuthor", new { id = author.Id }, showAuthor);
        }

        // DELETE: api/Authors/5
        [HttpDelete("{id:regex(^[[0-9]]{{1,9}}$)}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}