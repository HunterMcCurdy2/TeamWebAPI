using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProjectAPI.Data;
using TeamProjectAPI.Models;

namespace TeamProjectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoriteBooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoriteBooksController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/favoritebooks?id=#
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FavoriteBook>>> Get(int? id)
        {
            if (id == null || id == 0)
                return await _context.FavoriteBooks.Take(5).ToListAsync();

            var book = await _context.FavoriteBooks.FindAsync(id);
            if (book == null)
                return NotFound();

            return new List<FavoriteBook> { book };
        }

        // POST api/favoritebooks
        [HttpPost]
        public async Task<ActionResult<FavoriteBook>> Post(FavoriteBook book)
        {
            _context.FavoriteBooks.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
        }

        // PUT api/favoritebooks/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, FavoriteBook book)
        {
            if (id != book.Id)
                return BadRequest();

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.FavoriteBooks.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE api/favoritebooks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.FavoriteBooks.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.FavoriteBooks.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}