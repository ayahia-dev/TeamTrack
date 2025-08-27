using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TeamTrack.Application.Identity;


public class TokenRevocationMiddleware
{
    private readonly RequestDelegate _next;

    public TokenRevocationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IRevokedTokenRepository revokedTokenRepository)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");

        if (!string.IsNullOrEmpty(token))
        {
            var isRevoked = await revokedTokenRepository.IsTokenRevokedAsync(token);
            if (isRevoked)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Token has been revoked.");
                return;
            }
        }

        await _next(context);
    }
}