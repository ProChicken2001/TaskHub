using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskHub.Data;
using TaskHub.Dtos;
using TaskHub.Models;

namespace TaskHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly TaskHubDbContext _db;

        public UsersController(TaskHubDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var users = await _db.Users.AsNoTracking().Select(u => new
            {
                u.Id,
                u.Nombre,
                u.Email,
                u.FechaCreacion
            }).ToListAsync();

            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("El nombre es necesario");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest("El email es necesario");
            }

            var existe = await _db.Users.AnyAsync(u => u.Email == dto.Email);

            if (existe)
            {
                return BadRequest("El email ya existe");
            }

            var user = new User
            {
                Nombre = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                ContraHash = "temp"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                user.Id,
                user.Nombre,
                user.Email
            });
        }
    }
}
