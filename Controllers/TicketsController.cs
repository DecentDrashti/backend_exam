using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Support_Ticket_Management_Api.Models;

namespace Support_Ticket_Management_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        #region configuration field
        private readonly StmApiContext _context;
        public TicketsController(StmApiContext context)
        {
            _context = context;
        }
        #endregion

        #region Get All Tickets
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetTickets()
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            IQueryable<Ticket> query = _context.Tickets;

            if (role == "Manager")
            {
                // Manager sees all tickets
            }
            else if (role == "Support")
            {
                query = query.Where(t => t.AssignedTo == userId);
            }
            else if (role == "User")
            {
                query = query.Where(t => t.CreatedBy == userId);
            }
            else
            {
                return Forbid();
            }

            var tickets = await query.ToListAsync();
            return Ok(tickets);
        }
        #endregion
        //public async Task<IActionResult> GetTickets()
        //{
        //    var tickets = await _context.Tickets.ToListAsync();
        //    return Ok(tickets);
        //}

        #region postTickets
        [HttpPost]
        [Authorize(Roles = "Manager, User")]
        public async Task<IActionResult> PostTickets(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return Ok(ticket);
        }
        #endregion

        #region deleteticketbyid
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteTicketById(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null)
            {
                return NotFound();
            }
            _context.Tickets.Remove(ticket);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion

        //#region updateTicketsStatus
        //[HttpPatch("{id}/Status")]
        //public IActionResult UpdateTicketStatus(int id, TicketDto ticketDto)
        //{
        //    var existingTicket = _context.Tickets.Find(id);

        //    if (existingTicket == null)
        //        return NotFound();

        //    if (!string.IsNullOrEmpty(ticketDto.Status))
        //        existingTicket.Status = ticketDto.Status;

        //    _context.SaveChanges();

        //    return NoContent();
        //}
        //#endregion
        #region updatebystatus
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Manager, Support")]
        public IActionResult UpdateTicketStatus(int id, UpdateTicketStatusDto dto)
        {
            var ticket = _context.Tickets.Find(id);

            if (ticket == null)
                return NotFound();

            ticket.Status = dto.Status;

            _context.SaveChanges();

            return NoContent();
        }
        #endregion

        #region updatebystatus
        [HttpPatch("{id}/assign")]
        [Authorize(Roles = "Manager, Support")]
        public IActionResult UpdateTicketAssign(int id, UpdateTicketAssignDto dto)
        {
            var ticket = _context.Tickets.Find(id);

            if (ticket == null)
                return NotFound();

            ticket.AssignedTo = dto.AssignedTo;

            _context.SaveChanges();

            return NoContent();
        }
        #endregion

    }
}
