using CMART.GAMES.SERVICE;
using Microsoft.AspNetCore.Mvc;

namespace CMART.GAMES.API.Controllers

/// AuthController handles user authentication and JWT token generation.
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // ✅ Replace this with DB/Identity check later
            if (request.Username == "User1" && request.Password == "admin123")
                return Ok(new { Token = _authService.GenerateToken(request.Username, "Admin") });

            if (request.Username == "User2" && request.Password == "mod123")
                return Ok(new { Token = _authService.GenerateToken(request.Username, "Moderator") });

            if (request.Username == "User3" && request.Password == "readonly123")
                return Ok(new { Token = _authService.GenerateToken(request.Username, "ReadOnly") });

            return Unauthorized("Invalid username or password.");
        }
    }

    public class LoginRequest

    {
        // For simplicity, no validation attributes are added here.
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
