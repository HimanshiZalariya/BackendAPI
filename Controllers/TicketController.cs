using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Enums;
using BackendApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Controllers
{
    [ApiController]
    [Route("tickets")]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket(CreateTicketDTO dto)
        {
            var userId = int.Parse(User.FindFirst("NameIdentifier")?.Value);

            if (dto.Title.Length < 5 || dto.Description.Length < 10)
                return BadRequest("Title >=5 and Description >=10 chars required");

            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                CreatedById = userId
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return CreatedAtAction(null, new { ticket.Id, ticket.Title, ticket.Status });
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var userId = int.Parse(User.FindFirst("NameIdentifier")?.Value);
            var role = User.FindFirst("Role")?.Value;

            IQueryable<Ticket> query = _context.Tickets
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo);

            if (role == "USER") query = query.Where(t => t.CreatedById == userId);
            else if (role == "SUPPORT") query = query.Where(t => t.AssignedToId == userId);

            var tickets = await query
                .Select(t => new { t.Id, t.Title, t.Status, t.Priority, t.CreatedById, t.AssignedToId })
                .ToListAsync();

            return Ok(tickets);
        }

        [HttpPatch("{id}/assign")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> AssignTicket(int id, AssignDTO dto)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            var user = await _context.Users.FindAsync(dto.AssignedToId);
            if (user == null || user.Role == RoleEnum.USER)
                return BadRequest("Cannot assign ticket to USER role");

            ticket.AssignedToId = dto.AssignedToId;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateStatusDTO dto)
        {
            var ticket = await _context.Tickets.Include(t => t.StatusLogs).FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null) return NotFound();

            bool valid = ticket.Status switch
            {
                TicketStatus.OPEN => dto.NewStatus == TicketStatus.IN_PROGRESS,
                TicketStatus.IN_PROGRESS => dto.NewStatus == TicketStatus.RESOLVED,
                TicketStatus.RESOLVED => dto.NewStatus == TicketStatus.CLOSED,
                _ => false
            };
            if (!valid) return BadRequest("Invalid status transition");

            ticket.StatusLogs.Add(new TicketStatusLog
            {
                TicketId = ticket.Id,
                OldStatus = ticket.Status,
                NewStatus = dto.NewStatus,
                ChangedById = int.Parse(User.FindFirst("NameIdentifier")?.Value)
            });

            ticket.Status = dto.NewStatus;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}