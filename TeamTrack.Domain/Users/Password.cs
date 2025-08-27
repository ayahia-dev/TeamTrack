using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TeamTrack.Domain.Users
{
    public class Password
    {
        public string Value { get; private set; }
        public Password(string value)
        {
            if (!Regex.IsMatch(value, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*\W).{6,}$"))
                throw new ArgumentException("Password must be at least 6 characters and include uppercase, lowercase, digit, and special character.");
            Value = value;
        }
        public bool Verify(string plainText)
        {
            return Value == plainText;
        }
        public override string ToString() => Value;
       
    }
}
