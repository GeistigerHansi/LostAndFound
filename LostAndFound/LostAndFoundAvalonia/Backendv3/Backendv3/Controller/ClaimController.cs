using LostAndFound.WPF.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.DTOs;
using Server.EF_Core;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]s")] // → /api/Claims
    public class ClaimController : ControllerBase
    {
        private readonly Context _context;

        public ClaimController(Context context)
        {
            _context = context;
        }

        // ── Mapping Helper ────────────────────────────────────────────────

        private static ClaimDto ToDto(Claim claim) => new ClaimDto
        {
            Id              = claim.Id,
            ItemId          = claim.ItemId,
            ClaimantName    = claim.ClaimantName,
            ClaimantContact = claim.ClaimantContact,
            ClaimDate       = claim.ClaimDate,
            Description     = claim.Description,
            IsApproved      = claim.IsApproved
        };

        private static Claim ToEntity(CreateClaimDto dto) => new Claim
        {
            ItemId          = dto.ItemId,
            ClaimantName    = dto.ClaimantName,
            ClaimantContact = dto.ClaimantContact,
            Description     = dto.Description,
            ClaimDate       = DateTime.Now,
            IsApproved      = dto.IsApproved
        };

        // ── Endpoints ─────────────────────────────────────────────────────

        // GET /api/Claims
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClaimDto>>> Get()
        {
            var claims = await _context.Claims.ToListAsync();
            return Ok(claims.Select(ToDto));
        }

        // GET /api/Claims/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ClaimDto>> Get(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();
            return Ok(ToDto(claim));
        }

        // GET /api/Claims/ByItem/3
        [HttpGet("ByItem/{itemId}")]
        public async Task<ActionResult<IEnumerable<ClaimDto>>> GetByItem(int itemId)
        {
            var claims = await _context.Claims
                .Where(c => c.ItemId == itemId)
                .ToListAsync();
            return Ok(claims.Select(ToDto));
        }

        // POST /api/Claims
        [HttpPost]
        public async Task<ActionResult<ClaimDto>> Post([FromBody] CreateClaimDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Sicherstellen, dass das referenzierte Item existiert
            var itemExists = await _context.Items.AnyAsync(i => i.Id == dto.ItemId);
            if (!itemExists)
                return BadRequest(new { error = $"Item mit ID {dto.ItemId} existiert nicht." });

            var claim = ToEntity(dto);
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = claim.Id }, ToDto(claim));
        }

        // PUT /api/Claims/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CreateClaimDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _context.Claims.FindAsync(id);
            if (existing == null) return NotFound();

            existing.ClaimantName    = dto.ClaimantName;
            existing.ClaimantContact = dto.ClaimantContact;
            existing.Description     = dto.Description;
            existing.IsApproved      = dto.IsApproved;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/Claims/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
