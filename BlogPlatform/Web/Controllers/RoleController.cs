using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Core.DTOs;
using BlogPlatform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BlogPlatform.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoleController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _context.Roles
                .Select(r => new RoleDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
                return NotFound(new { message = $"Role with ID {id} not found" });

            var roleDto = new RoleDTO
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                CreatedAt = role.CreatedAt
            };

            return Ok(roleDto);
        }

        [HttpPost("assign")]
        [Authorize(Roles = "Admin")] // Только администратор может назначать роли
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDTO assignRoleDto)
        {
            try
            {
                // Проверяем существование пользователя и роли
                var user = await _context.Users.FindAsync(assignRoleDto.UserId);
                var role = await _context.Roles.FindAsync(assignRoleDto.RoleId);

                if (user == null)
                    return NotFound(new { message = $"User with ID {assignRoleDto.UserId} not found" });

                if (role == null)
                    return NotFound(new { message = $"Role with ID {assignRoleDto.RoleId} not found" });

                // Проверяем, не назначена ли уже эта роль
                var existing = await _context.UserRoles
                    .FirstOrDefaultAsync(ur => ur.UserId == assignRoleDto.UserId && ur.RoleId == assignRoleDto.RoleId);

                if (existing != null)
                    return BadRequest(new { message = "Role already assigned to this user" });

                var userRole = new BlogPlatform.Core.Models.UserRole
                {
                    UserId = assignRoleDto.UserId,
                    RoleId = assignRoleDto.RoleId,
                    AssignedAt = DateTime.UtcNow
                };

                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Role '{role.Name}' assigned to user '{user.Username}'" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while assigning role", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserRoles(int userId)
        {
            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Role)
                .Select(ur => new
                {
                    RoleId = ur.RoleId,
                    RoleName = ur.Role.Name,
                    AssignedAt = ur.AssignedAt
                })
                .ToListAsync();

            return Ok(userRoles);
        }
    }
}