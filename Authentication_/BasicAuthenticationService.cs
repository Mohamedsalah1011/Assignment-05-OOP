using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication_
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private readonly Dictionary<string, (string Password, string Role)> users =
           new Dictionary<string, (string, string)>
       {
            { "alice", ("pass123", "Admin") },
            { "bob", ("bobpass", "User") },
            { "mohamed", ("mypass", "Manager") }
       };

        public bool AuthenticateUser(string username, string password)
        {
            if (users.ContainsKey(username))
            {
                return users[username].Password == password;
            }
            return false;
        }

        public bool AuthorizeUser(string username, string role)
        {
            if (users.ContainsKey(username))
            {
                return string.Equals(users[username].Role, role, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }
    }
}
