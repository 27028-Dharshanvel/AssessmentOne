using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Models;

namespace AssessmentOne.Repository
{
    internal interface IUserRepository
    {
        public void AddUser(User user);
        public List<User> ViewUsers();

        public void SaveUsers(List<User> users);
    }
}
