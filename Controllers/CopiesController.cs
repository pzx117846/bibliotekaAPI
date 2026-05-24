using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bibliotekaAPI.Data;
using bibliotekaAPI.Models;
using bibliotekaAPI.DTOs;

namespace bibliotekaAPI.Controllers
{
    [Route("copies")]
    [ApiController]
    public class CopiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CopiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Copies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowCopy>>> GetCopies()
        {
            return await _context.Copies
                .Include(c => c.Book)
                    .ThenInclude(b => b.Author)
                .Select(c => new ShowCopy(c))
                .ToListAsync();
        }

        // GET: api/Copies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ShowCopy>> GetCopy(int id)
        {
            var copy = await _context.Copies
                .Include(c => c.Book)
                    .ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (copy == null)
            {
                return NotFound();
            }

            return new ShowCopy(copy);
        }

        // PUT: api/Copies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCopy(int id, CreateCopy inputCopy)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            var bookExists = await _context.Books.AnyAsync(b => b.Id == inputCopy.bookId);
            if (!bookExists)
            {
                return BadRequest("Nie ma takiej książki");
            }

            copy.bookId = inputCopy.bookId;
            copy.code = inputCopy.code;

            _context.Entry(copy).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Copies.Any(c => c.Id == id))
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

        // POST: api/Copies
        [HttpPost]
        public async Task<ActionResult<ShowCopy>> PostCopy(CreateCopy inputCopy)
        {
            var bookExists = await _context.Books.AnyAsync(b => b.Id == inputCopy.bookId);
            if (!bookExists)
            {
                return BadRequest("Nie ma takiej książki");
            }

            var copy = new Copy
            {
                bookId = inputCopy.bookId,
                code = inputCopy.code
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            var createdCopy = await _context.Copies
                .Include(c => c.Book)
                    .ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(c => c.Id == copy.Id);

            return CreatedAtAction("GetCopy", new { id = copy.Id }, new ShowCopy(createdCopy!));
        }

        // DELETE: api/Copies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);
            if (copy == null)
            {
                return NotFound();
            }

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}