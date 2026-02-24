using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Support_Ticket_Management_Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace Support_Ticket_Management_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        #region configuration field
        private readonly StmApiContext _context;
        public UsersController(StmApiContext context)
        {
            _context = context;
        }
        #endregion

        #region Get All Users
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .ToListAsync();

            var response = users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                CreatedAt = u.CreatedAt,
                Role = new RoleDto
                {
                    Id = u.Role.Id,
                    Name = u.Role.Name
                }
            }).ToList();

            return Ok(response);
        }
        //public async Task<IActionResult> GetUsers()
        //{
        //    var users = await _context.Users.ToListAsync();
        //    return Ok(users);
        //}
        #endregion

        #region postUsers
        [HttpPost]
        [Authorize(Roles = "Manager")]
        [HttpPost]
        public async Task<IActionResult> PostUsers(User dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                RoleId = dto.RoleId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var createdUser = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            var response = new UserResponseDto
            {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email,
                CreatedAt = createdUser.CreatedAt,
                Role = new RoleDto
                {
                    Id = createdUser.Role.Id,
                    Name = createdUser.Role.Name
                }
            };

            return Ok(response);
        //_context.Users.Add(user);
        //await _context.SaveChangesAsync();
        //return Ok(user);
    }
        #endregion

        //#region getbyid
        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetUserById(int id)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(user);
        //}
        //#endregion

        //#region deleteUserbyid
        //[HttpDelete("{id}")]
        //public IActionResult DeleteUserById(int id)
        //{
        //    var user = _context.Users.Find(id);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }
        //    _context.Users.Remove(user);
        //    _context.SaveChanges();
        //    return NoContent();
        //}
        //#endregion

        //#region updateUser
        //[HttpPut("{id}")]
        //public IActionResult UpdateUser(int id, User user)
        //{
        //    if (id != user.Id) // Ensure route ID matches the customer ID
        //    {
        //        return BadRequest();
        //    }
        //    var existinguser = _context.Users.Find(id);
        //    if (existinguser == null)
        //    {
        //        return NotFound();
        //    }
        //    existinguser.Id = user.Id;
        //    existinguser.Name = user.Name;
        //    existinguser.Email = user.Email;
        //    existinguser.Password = user.Password;
        //    existinguser.RoleId = user.RoleId;
        //    _context.Users.Update(existinguser);
        //    _context.SaveChanges();
        //    return NoContent();
        //}
        //#endregion

        //#region updateuser(patch) for this you need a separate DTO class to handle partial updates which shows the field is nullable and you need to check for null before updating the field in the database so that you can have a partial update without affecting the other fields in the database but as of now we will go with giving full data 
        //        [HttpPatch("{id}")]
        //public IActionResult UpdateUser(int id, UpdateUserDto userDto)
        //{
        //    var existingUser = _context.Users.Find(id);

        //    if (existingUser == null)
        //        return NotFound();

        //    // Only update fields that are provided
        //    if (userDto.Name != null)
        //        existingUser.Name = userDto.Name;

        //    if (userDto.Email != null)
        //        existingUser.Email = userDto.Email;

        //    if (userDto.Password != null)
        //        existingUser.Password = userDto.Password;

        //    if (userDto.RoleId.HasValue)
        //        existingUser.RoleId = userDto.RoleId.Value;

        //    _context.SaveChanges();

        //    return NoContent();
        //}
    }
}