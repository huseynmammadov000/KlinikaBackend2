using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace VuqarDoctorBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        [HttpGet("validate")]
        public IActionResult ValidateToken()
        {
            if (User.Identity?.IsAuthenticated ?? false)
            {
                // Kullanıcı doğrulandı, kullanıcı bilgilerini dönebilirsiniz
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

                return Ok(new
                {
                    message = "Token is valid.",
                    userId,
                    roles
                });
            }
            else
            {
                return Unauthorized(new { message = "Token is invalid or expired." });
            }
        }
    }
}
