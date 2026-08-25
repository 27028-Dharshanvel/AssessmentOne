using AssessmentOne.Repository;
using AssessmentOne.Services;
using AssessmentOne.View;

namespace AssessmentOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                IUserRepository userRepository = new UserPersistenceRepository();
                ITaskRepository taskRepository = new TaskPersistenceRepository(); 
                UserService userService = new UserService(userRepository);
                TaskService taskService = new TaskService(taskRepository);
                UserView userView = new UserView(userService , taskService);
                userView.ShowUserMenu();
            }
            catch
            {
                Console.WriteLine("Something went wrong...Press any key to exit");
                Console.ReadKey();
            }
        }
    }
}
