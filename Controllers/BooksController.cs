using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bibliotekaAPI.Data;
using bibliotekaAPI.Models;
using bibliotekaAPI.DTOs;

namespace bibliotekaAPI.Controllers
{
    [Route("books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public Microsoft.AspNetCore.Mvc.ActionResult<bibliotekaAPI.DTOs.ShowBook> GetBook { get; private set; }

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowBook>>> GetBooks()
        {
            return await _context.Books
                .Include(b => b.Author)
                .Select(b => new ShowBook(b))
                .ToListAsync();
        }

        // GET: api/Books/5
        [HttpGet("{id:regex(^[[0-9]]{{1,9}}$)}")]
        public async Task<ActionResult<ShowBook>> GetBookById(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return new ShowBook(book);
        }

        // PUT: api/Books/5
        [HttpPut("{id:regex(^[[0-9]]{{1,9}}$)}")]
        public async Task<IActionResult> PutBook(int id, CreateBook inputBook)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == inputBook.authorId);
            if (!authorExists)
            {
                return BadRequest("Podany autor nie istnieje.");
            }

            book.title = inputBook.title;
            book.authorId = inputBook.authorId;
            book.year = inputBook.year;

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Books.Any(b => b.Id == id))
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

        // POST: api/Books
        [HttpPost]
        public async Task<ActionResult<ShowBook>> PostBook(CreateBook inputBook)
        {
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == inputBook.authorId);
            if (!authorExists)
            {
                return BadRequest("Nie istnieje taki autor");
            }

            var book = new Book
            {
                title = inputBook.title,
                authorId = inputBook.authorId,
                year = inputBook.year
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var createdBook = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == book.Id);

            return CreatedAtAction("GetBookById", new { id = book.Id }, new ShowBook(createdBook!));
        }

        // DELETE: api/Books/5
        [HttpDelete("{id:regex(^[[0-9]]{{1,9}}$)}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}