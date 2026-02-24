using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Support_Ticket_Management_Api.Models;

namespace Support_Ticket_Management_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        #region configuration field
        private readonly StmApiContext _context;
        public CommentsController(StmApiContext context)
        {
            _context = context;
        }
        #endregion
        //#region Get All Ticketscomments
        //[HttpGet]
        //public async Task<IActionResult> GetTickets()
        //{
        //    var tickets = await _context.TicketComments.ToListAsync();
        //    return Ok(tickets);
        //}
        //#endregion
        #region getbyid
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(int id)
        {
            var comment = await _context.TicketComments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            return Ok(comment);
        }
        #endregion

        #region postcomment
        [HttpPost]
        public async Task<IActionResult> PostComments(TicketComment comment)
        {
            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();
            return Ok(comment);
        }
        #endregion

        #region updatecomments
        [HttpPatch("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult UpdateComment(int id, updateCommentDto dto)
        {
            var ticket = _context.TicketComments.Find(id);

            if (ticket == null)
                return NotFound();

            ticket.Comment = dto.Comment;

            _context.SaveChanges();

            return NoContent();
        }
        #endregion

        #region
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteComment(int id)
        {
            var comment = _context.TicketComments.Find(id);
            if (comment == null)
            {
                return NotFound();
            }
            _context.TicketComments.Remove(comment);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion

    }
}
