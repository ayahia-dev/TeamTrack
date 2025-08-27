using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Identity
{
    public interface IRevokedTokenRepository
    {
        Task RevokeTokenAsync(string token, DateTime expiryDate);
        Task<bool> IsTokenRevokedAsync(string token);
    }
}
