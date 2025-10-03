using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProAutoApi.Data;
using ProAutoApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProAutoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetailsOrdersController : ControllerBase
    {
        private readonly ProAutoContext _context;

        public DetailsOrdersController(ProAutoContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetailsOrder>>> GetDetailsOrders()
        {
            return await _context.DetailsOrders
                .Include(d => d.Order)
                .Include(d => d.Product)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DetailsOrder>> GetDetailsOrder(int id)
        {
            var detailsOrder = await _context.DetailsOrders
                .Include(d => d.Order)
                .Include(d => d.Product)
                .FirstOrDefaultAsync(d => d.IdOrderDetail == id);

            if (detailsOrder == null)
            {
                return NotFound();
            }

            return detailsOrder;
        }

        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<IEnumerable<DetailsOrder>>> GetDetailsByOrder(int orderId)
        {
            return await _context.DetailsOrders
                .Include(d => d.Product)
                .Where(d => d.IdOrder == orderId)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<DetailsOrder>> PostDetailsOrder(DetailsOrder detailsOrder)
        {
            _context.DetailsOrders.Add(detailsOrder);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDetailsOrder), new { id = detailsOrder.IdOrderDetail }, detailsOrder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDetailsOrder(int id, DetailsOrder detailsOrder)
        {
            if (id != detailsOrder.IdOrderDetail)
            {
                return BadRequest();
            }

            _context.Entry(detailsOrder).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetailsOrderExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDetailsOrder(int id)
        {
            var detailsOrder = await _context.DetailsOrders.FindAsync(id);
            if (detailsOrder == null)
            {
                return NotFound();
            }

            _context.DetailsOrders.Remove(detailsOrder);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DetailsOrderExists(int id)
        {
            return _context.DetailsOrders.Any(e => e.IdOrderDetail == id);
        }
    }
}
