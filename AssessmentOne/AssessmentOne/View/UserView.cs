using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Services;

namespace AssessmentOne.View
{
    internal class UserView
    {
        private UserService _userService;
        public UserView(UserService userService) 
        { 
            _userService = userService;
        }
        bool isAppRunning = true;
        public void ShowUserMenu()
        {
            while (isAppRunning)
            {

                Console.WriteLine("======To Do List Application========");

                Console.WriteLine(@"1.Login
2.Create new Account
3.Exit");
                int choice = 0;
                int.TryParse(Console.ReadLine(), out choice);
                switch (choice)
                {
                    case 1:
                        {
                            string userName;
                            string password;
                            Console.WriteLine("Enter username");
                            userName = Console.ReadLine();
                            Console.WriteLine("Enter password");
                            password = Console.ReadLine();

                            if (_userService.LogInUser(userName, password))
                            {
                                Console.WriteLine("Logged in");
                            }
                        }
                        break;
                    case 2:
                        {
                            string userName;
                            string password;
                            Console.WriteLine("Enter new username : ");
                            userName = Console.ReadLine();
                            Console.WriteLine("Enter new password : ");
                            password = Console.ReadLine();

                            if (_userService.RegisterUser(userName, password))
                            {
                                Console.WriteLine("User added.");
                            }
                        }
                        break;

                    case 3:
                        isAppRunning = false;
                        Console.ReadKey();
                        break;
                }
            }
            
        }
       
    }
}
