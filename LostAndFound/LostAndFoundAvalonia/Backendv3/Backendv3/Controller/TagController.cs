using LostAndFound.WPF.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.DTOs;
using Server.EF_Core;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]s")] // → /api/Tags
    public class TagController : ControllerBase
    {
        private readonly Context _context;

        public TagController(Context context)
        {
            _context = context;
        }

        private static TagDto ToDto(Tag tag) => new TagDto { Id = tag.Id, Name = tag.Name };

        // GET /api/Tags
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TagDto>>> Get()
        {
            var tags = await _context.Tags.OrderBy(t => t.Name).ToListAsync();
            return Ok(tags.Select(ToDto));
        }

        // GET /api/Tags/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TagDto>> Get(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return NotFound();
            return Ok(ToDto(tag));
        }

        // GET /api/Tags/5/Items  – alle Items mit diesem Tag
        [HttpGet("{id}/Items")]
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetItems(int id)
        {
            var tag = await _context.Tags
                .Include(t => t.Items)
                    .ThenInclude(i => i.Tags)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tag == null) return NotFound();

            var items = tag.Items.Select(i => new ItemDto
            {
                Id          = i.Id,
                Title       = i.Title,
                Description = i.Description,
                Location    = i.Location,
                FoundDate   = i.FoundDate,
                Category    = i.Category,
                Status      = i.Status,
                Tags        = i.Tags.Select(t => new TagDto { Id = t.Id, Name = t.Name }).ToList()
            });

            return Ok(items);
        }

        // POST /api/Tags
        [HttpPost]
        public async Task<ActionResult<TagDto>> Post([FromBody] CreateTagDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Duplikat-Prüfung (case-insensitive)
            var exists = await _context.Tags.AnyAsync(t => t.Name.ToLower() == dto.Name.ToLower());
            if (exists)
                return Conflict(new { error = $"Tag \"{dto.Name}\" existiert bereits." });

            var tag = new Tag { Name = dto.Name.Trim() };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = tag.Id }, ToDto(tag));
        }

        // PUT /api/Tags/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CreateTagDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return NotFound();

            var duplicate = await _context.Tags.AnyAsync(t => t.Name.ToLower() == dto.Name.ToLower() && t.Id != id);
            if (duplicate)
                return Conflict(new { error = $"Tag \"{dto.Name}\" existiert bereits." });

            tag.Name = dto.Name.Trim();
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/Tags/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return NotFound();

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
