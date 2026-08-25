using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Models;
using AssessmentOne.Repository;

namespace AssessmentOne.Services
{
    internal class UserService
    {
        private IUserRepository userRepository;
        public UserService(IUserRepository userRepository) 
        {
            this.userRepository = userRepository;
        }
        public bool RegisterUser(string username, string password)
        {
            User user = new User();
            user.UserId = new Guid();
            user.UserName = username;
            user.Password = password;
            userRepository.AddUser(user);
            return true;
        }

        public bool LogInUser(string username, string password)
        {
            return true;
        }
    }
}
