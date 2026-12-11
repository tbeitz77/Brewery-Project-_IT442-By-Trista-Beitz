using bitsEFClasses.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Brewery_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientInventoryAdditionsController : ControllerBase
    {
        private readonly bitsContext _context;

        public IngredientInventoryAdditionsController(bitsContext context)
        {
            _context = context;
        }

        // GET: api/IngredientInventoryAdditions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredientInventoryAddition>>> GetAll()
        {
            return await _context.IngredientInventoryAdditions
                .Include(a => a.Ingredient)
                .Include(a => a.Supplier)
                .AsNoTracking()
                .ToListAsync();
        }

        // GET: api/IngredientInventoryAdditions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IngredientInventoryAddition>> GetOne(int id)
        {
            var addition = await _context.IngredientInventoryAdditions
                .Include(a => a.Ingredient)
                    .ThenInclude(i => i.UnitType)
                .Include(a => a.Supplier)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.IngredientInventoryAdditionId == id);

            if (addition == null) return NotFound();
            return addition;
        }

        // POST: api/IngredientInventoryAdditions
        [HttpPost]
        public async Task<ActionResult<IngredientInventoryAddition>> Post(IngredientInventoryAddition addition)
        {
            var ingredient = await _context.Ingredients.FindAsync(addition.IngredientId);
            if (ingredient == null) return BadRequest("Ingredient not found.");

            addition.QuantityRemaining ??= addition.Quantity;
            _context.IngredientInventoryAdditions.Add(addition);
            ingredient.OnHandQuantity += addition.Quantity;
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOne),
                new { id = addition.IngredientInventoryAdditionId }, addition);
        }
        // PUT: api/IngredientInventoryAdditions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, IngredientInventoryAddition addition)
        {
            if (id != addition.IngredientInventoryAdditionId) return BadRequest("Id mismatch.");

            var existing = await _context.IngredientInventoryAdditions.FindAsync(id);
            if (existing == null) return NotFound();

            var ingredient = await _context.Ingredients.FindAsync(existing.IngredientId);
            if (ingredient == null) return BadRequest("Ingredient not found.");

            // keep on-hand in sync with the change in quantity
            ingredient.OnHandQuantity += addition.Quantity - existing.Quantity;

            existing.OrderDate = addition.OrderDate;
            existing.EstimatedDeliveryDate = addition.EstimatedDeliveryDate;
            existing.TransactionDate = addition.TransactionDate;
            existing.SupplierId = addition.SupplierId;
            existing.Quantity = addition.Quantity;
            existing.QuantityRemaining = addition.QuantityRemaining;
            existing.UnitCost = addition.UnitCost;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/IngredientInventoryAdditions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var addition = await _context.IngredientInventoryAdditions.FindAsync(id);
            if (addition == null) return NotFound();

            var ingredient = await _context.Ingredients.FindAsync(addition.IngredientId);
            if (ingredient != null) ingredient.OnHandQuantity -= addition.Quantity;

            _context.IngredientInventoryAdditions.Remove(addition);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}