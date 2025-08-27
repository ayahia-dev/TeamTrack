using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Identity
{
    public class LogoutCommand
    {
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
