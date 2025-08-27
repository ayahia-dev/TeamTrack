using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTrack.Application.Identity;
using TeamTrack.Application.Users;
namespace TeamTrack.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly RegisterUserCommandHandler _handler;
        private readonly LoginUserCommandHandler _loginHandler;
        private readonly GetUsersQueryHandler _handlerQ;
        private readonly LogoutCommandHandler _logoutCommandHandler;
        public UserController(RegisterUserCommandHandler handler, LoginUserCommandHandler loginhandler, GetUsersQueryHandler handlerQ, LogoutCommandHandler logoutCommandHandler)
        {
            _handler = handler;
            _loginHandler = loginhandler;
            _handlerQ = handlerQ;
            _logoutCommandHandler = logoutCommandHandler;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            try
            {
                await _handler.HandleAsync(command);
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var token = await _loginHandler.HandleAsync(command);
            if (token == null)
                return Unauthorized("Invalid email or password.");

            return Ok(new { Token = token });
        }
        [HttpGet("users")]
            public async Task<IActionResult> GetUsers(
        [FromQuery] string? name,
        [FromQuery] DateTime? createdFrom,
        [FromQuery] DateTime? createdTo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
            {
            var query = new GetUsersQuery(name, createdFrom, createdTo, page, pageSize);
            var result = await _handlerQ.HandleAsync(query);
            return Ok(result);
             }



        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var expiry = GetExpiryFromToken(token);

            var command = new LogoutCommand
            {
                Token = token,
                ExpiryDate = expiry
            };

            await _logoutCommandHandler.HandleAsync(command);
            return Ok(new { message = "Logged out successfully" });
        }

        private DateTime GetExpiryFromToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.ValidTo;
        }
    }
}

