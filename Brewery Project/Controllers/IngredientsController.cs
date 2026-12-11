using bitsEFClasses.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Brewery_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientsController : ControllerBase
    {
        private readonly bitsContext _context;

        public IngredientsController(bitsContext context)
        {
            _context = context;
        }

        // GET: api/Ingredients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ingredient>>> GetAll()
        {
            return await _context.Ingredients
                .Include(i => i.IngredientType)
                .Include(i => i.UnitType)
                .OrderBy(i => i.Name)
                .AsNoTracking()
                .ToListAsync();
        }

        // GET: api/Ingredients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ingredient>> GetOne(int id)
        {
            var ingredient = await _context.Ingredients
                .Include(i => i.IngredientType)
                .Include(i => i.UnitType)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.IngredientId == id);

            if (ingredient == null) return NotFound();
            return ingredient;
        }

        // GET: api/Ingredients/belowreorder
        // Watchlist: ingredients at or under their reorder point
        [HttpGet("belowreorder")]
        public async Task<ActionResult<IEnumerable<Ingredient>>> GetBelowReorder()
        {
            return await _context.Ingredients
                .Include(i => i.UnitType)
                .Where(i => i.OnHandQuantity <= i.ReorderPoint)
                .OrderBy(i => i.Name)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}