using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using TeamTrack.Application.Identity;

namespace TeamTrack.Infrastructure.Identity
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid UserId
        {
            get
            {
                var claim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
                return Guid.TryParse(claim?.Value, out var guid) ? guid : Guid.Empty;
            }
        }
    }
}