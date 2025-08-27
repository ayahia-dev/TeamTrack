using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Users
{
    public class LoginUserCommand
    {
        [Required]
        public string Email { get; set; } = default!;
        [Required] 
        public string Password { get; set; } = default!;
    }
}
