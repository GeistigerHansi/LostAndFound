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
            Status      = item.Status,
            Tags        = item.Tags.Select(t => new TagDto { Id = t.Id, Name = t.Name }).ToList()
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
            var query = _context.Items.Include(i => i.Tags).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(i =>
                    i.Title.Contains(search) ||
                    i.Location.Contains(search) ||
                    i.Category.Contains(search) ||
                    i.Tags.Any(t => t.Name.Contains(search)));
            }

            var items = await query.ToListAsync();
            return Ok(items.Select(ToDto));
        }

        // GET /api/Items/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> Get(int id)
        {
            var item = await _context.Items.Include(i => i.Tags).FirstOrDefaultAsync(i => i.Id == id);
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

            var claims = _context.Claims.Where(c => c.ItemId == id);
            _context.Claims.RemoveRange(claims);

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ── Tag-Zuordnung (n:m) ───────────────────────────────────────────

        // GET /api/Items/5/Tags
        [HttpGet("{id}/Tags")]
        public async Task<ActionResult<IEnumerable<TagDto>>> GetTags(int id)
        {
            var item = await _context.Items.Include(i => i.Tags).FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();
            return Ok(item.Tags.Select(t => new TagDto { Id = t.Id, Name = t.Name }));
        }

        // PUT /api/Items/5/Tags  – setzt die Tag-Liste komplett neu
        [HttpPut("{id}/Tags")]
        public async Task<IActionResult> SetTags(int id, [FromBody] List<int> tagIds)
        {
            var item = await _context.Items.Include(i => i.Tags).FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            var tags = await _context.Tags.Where(t => tagIds.Contains(t.Id)).ToListAsync();

            item.Tags.Clear();
            foreach (var tag in tags)
                item.Tags.Add(tag);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST /api/Items/5/Tags/3  – fügt einen Tag hinzu
        [HttpPost("{id}/Tags/{tagId}")]
        public async Task<IActionResult> AddTag(int id, int tagId)
        {
            var item = await _context.Items.Include(i => i.Tags).FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound(new { error = $"Item {id} nicht gefunden." });

            var tag = await _context.Tags.FindAsync(tagId);
            if (tag == null) return NotFound(new { error = $"Tag {tagId} nicht gefunden." });

            if (!item.Tags.Any(t => t.Id == tagId))
            {
                item.Tags.Add(tag);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // DELETE /api/Items/5/Tags/3  – entfernt einen Tag
        [HttpDelete("{id}/Tags/{tagId}")]
        public async Task<IActionResult> RemoveTag(int id, int tagId)
        {
            var item = await _context.Items.Include(i => i.Tags).FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            var tag = item.Tags.FirstOrDefault(t => t.Id == tagId);
            if (tag == null) return NotFound(new { error = $"Tag {tagId} ist diesem Item nicht zugeordnet." });

            item.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
