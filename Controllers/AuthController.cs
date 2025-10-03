using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProAutoApi.Data;
using ProAutoApi.DTOs;
using System.Linq;
using System.Threading.Tasks;

namespace ProAutoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ProAutoContext _context;

        public AuthController(ProAutoContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<StaffDto>> Login([FromBody] LoginDto loginDto)
        {
            var staff = await _context.Staff
                .FirstOrDefaultAsync(s => s.Login == loginDto.Login && s.Password == loginDto.Password);

            if (staff == null)
            {
                return Unauthorized(new { message = "Неверный логин или пароль" });
            }

            return Ok(new StaffDto
            {
                IdStaff = staff.IdStaff,
                Surname = staff.Surname,
                Name = staff.Name,
                Email = staff.Email,
                Number = staff.Number,
                Login = staff.Login,
                Position = staff.Position
            });
        }
    }
}
