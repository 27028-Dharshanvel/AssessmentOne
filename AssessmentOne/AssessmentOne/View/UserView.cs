using AssessmentOne.Services;

namespace AssessmentOne.View
{
    internal class UserView
    {
        public UserService _userService;
        public TaskService _taskService;
        public TaskView taskView;

        public UserView(
            UserService userService,
            TaskService taskservice)
        {
            _userService = userService;
            _taskService = taskservice;

            this.taskView = new TaskView(_taskService);
        }

        bool isAppRunning = true;

        public void ShowUserMenu()
        {
            while (isAppRunning)
            {
                try
                {
                    Console.WriteLine(
                        "======To Do List Application========");

                    Console.WriteLine(@"
1.Login
2.Create new Account
3.Exit");

                    int choice;
                    int.TryParse(Console.ReadLine(), out choice);

                    switch (choice)
                    {
                        case 1:
                            {
                                Console.WriteLine("Enter username");
                                string username = Console.ReadLine();

                                Console.WriteLine("Enter password");
                                string password = Console.ReadLine();

                                Guid userId;

                                if (_userService.LogInUser(
                                    username,
                                    password,
                                    out userId))
                                {
                                    Console.WriteLine("Logged In");

                                    taskView.ShowTaskMenu(userId);
                                }
                                else
                                {
                                    Console.WriteLine("Login Failed");
                                }

                                break;
                            }

                        case 2:
                            {
                                Console.WriteLine("Enter username:");
                                string username =
                                    Console.ReadLine();

                                Console.WriteLine("Enter password:");
                                string password =
                                    Console.ReadLine();

                                if (_userService.RegisterUser(
                                    username,
                                    password))
                                {
                                    Console.WriteLine(
                                        "User Registered");
                                }

                                break;
                            }

                        case 3:
                            isAppRunning = false;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
