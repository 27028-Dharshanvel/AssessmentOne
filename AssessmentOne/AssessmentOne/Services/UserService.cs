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
            try
            {
                User user = new User();

                user.UserId = Guid.NewGuid();
                user.UserName = username;
                user.Password = password;

                userRepository.AddUser(user);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool LogInUser(
            string username,
            string password,
            out Guid UserId)
        {
            try
            {
                List<User> users = userRepository.ViewUsers();

                foreach (User user in users)
                {
                    if (string.Equals(
                        user.UserName,
                        username,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        if (user.Password == password)
                        {
                            UserId = user.UserId;
                            return true;
                        }
                    }
                }

                UserId = Guid.Empty;
                return false;
            }
            catch
            {
                UserId = Guid.Empty;
                return false;
            }
        }
    }
}