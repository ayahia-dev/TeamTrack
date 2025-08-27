using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Users
{
    public class UsersListResponseDto
    {
        public List<UserDto> Users { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
