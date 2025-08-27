using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TeamTrack.Domain.Users
{
    public class Email
    {
        public String Value { get; private set; }
        public Email(string value)
        {
            if(string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value,@"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
         
                throw new ArgumentException("Invalid email format");
            
            Value = value;
        }
        public override string ToString() => Value;
    }
}
