using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssessmentOne.Models
{
    internal class User
    {
        public User()
        {
            
        }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        public User Clone()
        {
            return new User
            {
                UserId = UserId,
                UserName = UserName,
                Password = Password
            };
        }
    }
}
