using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pos_backend.Exceptions
{
    public class AuthenticationException : Exception
    {
        public AuthenticationException(string message) : base(message)
        {
        }
    }
    public class AccountLockedException : Exception
    {
        public AccountLockedException(string message) : base(message)
        {
        }
    }
}