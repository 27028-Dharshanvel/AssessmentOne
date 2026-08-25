using AssessmentOne.Repository;
using AssessmentOne.Services;
using AssessmentOne.View;

namespace AssessmentOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IUserRepository userRepository = new UserRepository();
            UserService userService = new UserService(userRepository);
            UserView userView = new UserView(userService);
            userView.ShowUserMenu();
        }
    }
}
