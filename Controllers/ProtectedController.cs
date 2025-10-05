using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // JWT doğrulaması gerektirir
    public class ProtectedController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProtectedData()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

            return Ok(new
            {
                message = "Bu korumalı bir endpoint'tir.",
                userId = userId,
                userEmail = userEmail,
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")] // Admin rolü gerektirir
        public IActionResult GetAdminData()
        {
            return Ok(new
            {
                message = "Bu sadece admin kullanıcılar için erişilebilir.",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
