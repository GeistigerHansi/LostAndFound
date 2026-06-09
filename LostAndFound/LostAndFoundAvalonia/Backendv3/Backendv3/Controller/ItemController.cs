using LostAndFound.WPF.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.DTOs;
using Server.EF_Core;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]s")] // → /api/Items
    public class ItemController : ControllerBase
    {
        private readonly Context _context;

        public ItemController(Context context)
        {
            _context = context;
        }

        // ── Mapping Helper ────────────────────────────────────────────────

        private static ItemDto ToDto(Item item) => new ItemDto
        {
            Id          = item.Id,
            Title       = item.Title,
            Description = item.Description,
            Location    = item.Location,
            FoundDate   = item.FoundDate,
            Category    = item.Category,
            Status      = item.Status
        };

        private static Item ToEntity(CreateItemDto dto) => new Item
        {
            Title       = dto.Title,
            Description = dto.Description,
            Location    = dto.Location,
            FoundDate   = dto.FoundDate,
            Category    = dto.Category,
            Status      = dto.Status
        };

        // ── Endpoints ─────────────────────────────────────────────────────

        // GET /api/Items
        // GET /api/Items?search=Schlüssel
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemDto>>> Get([FromQuery] string? search)
        {
            var query = _context.Items.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(i =>
                    i.Title.Contains(search) ||
                    i.Location.Contains(search) ||
                    i.Category.Contains(search));
            }

            var items = await query.ToListAsync();
            return Ok(items.Select(ToDto));
        }

        // GET /api/Items/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> Get(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(ToDto(item));
        }

        // POST /api/Items
        [HttpPost]
        public async Task<ActionResult<ItemDto>> Post([FromBody] CreateItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var item = ToEntity(dto);
            _context.Items.Add(item);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = item.Id }, ToDto(item));
        }

        // PUT /api/Items/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CreateItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _context.Items.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Title       = dto.Title;
            existing.Description = dto.Description;
            existing.Location    = dto.Location;
            existing.FoundDate   = dto.FoundDate;
            existing.Category    = dto.Category;
            existing.Status      = dto.Status;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/Items/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return NotFound();

            // Zugehörige Claims mitlöschen (Cascade via EF)
            var claims = _context.Claims.Where(c => c.ItemId == id);
            _context.Claims.RemoveRange(claims);

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
