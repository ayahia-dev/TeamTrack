using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Application.Identity;
using TeamTrack.Domain.Identity;
using TeamTrack.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace TeamTrack.Infrastructure.Identity
{
    public class RevokedTokenRepository : IRevokedTokenRepository
    {
        private readonly AppDbContext _context;

        public RevokedTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task RevokeTokenAsync(string token, DateTime expiryDate)
        {
            var revokedToken = new RevokedToken
            {
                Token = token,
                ExpiryDate = expiryDate
            };

            _context.RevokedTokens.Add(revokedToken);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsTokenRevokedAsync(string token)
        {
            return await _context.RevokedTokens
                .AnyAsync(t => t.Token == token && t.ExpiryDate > DateTime.UtcNow);
        }
    }
}
