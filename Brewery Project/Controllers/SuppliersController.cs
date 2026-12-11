using bitsEFClasses.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Brewery_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly bitsContext _context;

        public SuppliersController(bitsContext context)
        {
            _context = context;
        }

        // GET: api/Suppliers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetAll()
        {
            return await _context.Suppliers
                .OrderBy(s => s.Name)          // TODO: confirm Supplier has a Name property
                .AsNoTracking()
                .ToListAsync();
        }

        // GET: api/Suppliers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Supplier>> GetOne(int id)
        {
            var supplier = await _context.Suppliers
                // .Include(s => s.SupplierAddress)   // TODO: add once you know the navigation name
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SupplierId == id);

            if (supplier == null) return NotFound();
            return supplier;
        }
    }
}