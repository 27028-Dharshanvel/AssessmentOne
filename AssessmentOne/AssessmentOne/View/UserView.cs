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
        public void ShowUserMenu()
        {
            Console.WriteLine("======To Do List Application========");
            string userName;
            string password;
            Console.WriteLine("Enter username");
            userName = Console.ReadLine();
            Console.WriteLine("Enter password");
            password = Console.ReadLine();

            if(_userService.RegisterUser(userName, password))
            {
                Console.WriteLine("User added.");
            }
        }
       
    }
}
