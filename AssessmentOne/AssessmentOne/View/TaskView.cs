using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Models;
using AssessmentOne.Services;

namespace AssessmentOne.View
{
    internal class TaskView
    {

        private TaskService taskService;
        public TaskView(TaskService taskservice)
        {
            this.taskService = taskservice;
        }
        bool isLoggedIn = true;
        public void ShowTaskMenu(Guid userId)
        {
            while (isLoggedIn)
            {
                Console.WriteLine(@"1.View all tasks
2.Add new task
3.Edit a task
4.Delete a task
5.Log out");
                int choice = 0;
                int.TryParse(Console.ReadLine(), out choice);
                switch (choice)
                {
                    case 1:
                        {
                            string taskhead;
                            string taskdesc;
                            DateOnly taskdate;
                            string date;

                            Console.WriteLine("Enter task heading : ");
                            taskhead = Console.ReadLine();

                            Console.WriteLine("Enter task desc : ");
                            taskdesc = Console.ReadLine();

                            Console.WriteLine("Enter target date : ");
                            date = Console.ReadLine();

                            DateOnly.TryParseExact(date,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out taskdate);

                            Console.WriteLine(@"Choose task recurrence
1.Daily
2.Weekly
3.Monthly
4.Yearly");
                            int recurrenceChoice = 0;
                            int.TryParse(Console.ReadLine(), out recurrenceChoice);
                            TaskRecurrenceOptions recurrence = (TaskRecurrenceOptions)recurrenceChoice;

                            taskService.AddTask(taskhead, taskdesc, taskdate,recurrence, userId);
                        }
                        break;

                    case 2:
                        {
                            List<ToDoTask> tasks = taskService.ViewTasks();
                            foreach(ToDoTask task in tasks)
                            {
                                Console.WriteLine(@$"-----------------------------
TaskHead : {task.TaskHead}
TaskDesc : {task.TaskDescription}
TaskDate : {task.TaskDate}
TaskRecurrence : {task.TaskReccurence}");
                            }
                        }
                        break;

                    case 3:
                        break;
                }
            }
        }

            


    }
}
