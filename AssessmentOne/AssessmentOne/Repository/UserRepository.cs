using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Models;

namespace AssessmentOne.Repository
{
    internal class UserRepository : IUserRepository
    {
        private List<User> users = new List<User>();
        public void AddUser(User user)
        {
            users.Add(user);
        }

        public List<User> ViewUsers()
        {
            return users.Select(p => p.Clone()).ToList();
        }
    }
}
