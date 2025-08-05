using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProjectAPI.Data;
using TeamProjectAPI.Models;

namespace TeamProjectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BreakfastFoodsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BreakfastFoodsController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/breakfastfoods?id=#
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BreakfastFood>>> Get(int? id)
        {
            if (id == null || id == 0)
                return await _context.BreakfastFoods.Take(5).ToListAsync();

            var food = await _context.BreakfastFoods.FindAsync(id);
            if (food == null)
                return NotFound();

            return new List<BreakfastFood> { food };
        }

        // POST api/breakfastfoods
        [HttpPost]
        public async Task<ActionResult<BreakfastFood>> Post(BreakfastFood food)
        {
            _context.BreakfastFoods.Add(food);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = food.Id }, food);
        }

        // PUT api/breakfastfoods/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, BreakfastFood food)
        {
            if (id != food.Id)
                return BadRequest();

            _context.Entry(food).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.BreakfastFoods.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE api/breakfastfoods/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var food = await _context.BreakfastFoods.FindAsync(id);
            if (food == null)
                return NotFound();

            _context.BreakfastFoods.Remove(food);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}