using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Identity
{
    public class LogoutCommandHandler
    {
        private readonly IRevokedTokenRepository _repository;

        public LogoutCommandHandler(IRevokedTokenRepository repository)
        {
            _repository = repository;
        }

        public async Task HandleAsync(LogoutCommand command)
        {
            await _repository.RevokeTokenAsync(command.Token, command.ExpiryDate);
        }
    }
}
