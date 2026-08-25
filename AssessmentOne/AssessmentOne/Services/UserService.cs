using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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

        public bool LogInUser(string username, string password, out Guid UserId)
        {
            List <User> users = userRepository.ViewUsers();
            if(userRepository.ViewUsers().Count == 0)
            {
                UserId = default(Guid);
                return false;
            }
            else
            {
                foreach (User user in users)
                {
                    if (string.Equals(user.UserName, username, StringComparison.OrdinalIgnoreCase))
                    {
                        if (user.Password == password)
                        {
                            UserId = user.UserId;
                            return true;
                        }
                        UserId = default(Guid);
                        return false;
                    }
                }
                UserId = default(Guid);
                return false;
            }
        }
    }
}

/*using System;
using System.Collections.Generic;
using Assignment5.Helpers;
using Assignment5.Models;
using Assignment5.Repository;

namespace Assignment5.Services
{
    /// <summary>
    /// Service for managing user accounts.
    /// </summary>
    internal class UserService
    {
        private IUserRepository _inMemoryUserRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="repository">Instance of User repository.</param>
        public UserService(IUserRepository repository)
        {
            this._inMemoryUserRepository = repository;
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="username">User name.</param>
        /// <param name="errorMessage">Error message if registration fails.</param>
        /// <returns>True if registration is successful; otherwise false.</returns>
        public bool RegisterUser(string username, out string errorMessage)
        {
            errorMessage = string.Empty;

            foreach (User existingUser in this._inMemoryUserRepository.LoadUsers())
            {
                if (string.Equals(existingUser.UserName, username, StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Username already exists. Please choose a different username.";
                    return false;
                }
            }

            User newUser = new User
            {
                UserId = Guid.NewGuid(),
                UserName = username,
            };

            this._inMemoryUserRepository.AddUser(newUser);
            return true;
        }
        public bool LoginUser(string username, out Guid userId)
        {
            foreach (User existingUser in this._inMemoryUserRepository.LoadUsers())
            {
                if (string.Equals(existingUser.UserName, username, StringComparison.OrdinalIgnoreCase))
                {
                    userId = existingUser.UserId;
                    return true;
                }
            }

            userId = default(Guid);
            return false;
        }
    }
}
*/