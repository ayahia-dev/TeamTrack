using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Domain.Users
{
    public class User
    {
        public Guid Id { get; private set; }
        public String UserName { get; private set; }
        public Email Email { get; private set; }
        public Password Password { get; private set; }
        public UserRole Role { get; private set; }
        public DateTime CreatedDate { get; private set; }
        private User() { }

        public User(String userName, Email email , Password password , UserRole role)
        {
            UserName = userName;
            Email = email;
            Password = password;
            Role = role;
            CreatedDate= DateTime.Now;
        }
        public void UpdateRole(UserRole newRole)
        {
            Role = newRole;
        }
    }
}
