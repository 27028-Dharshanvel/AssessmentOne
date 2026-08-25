using System.Globalization;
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
            isLoggedIn = true;

            while (isLoggedIn)
            {
                Console.WriteLine(@"
1.View all tasks
2.Add new task
3.Edit a task
4.Delete a task
5.Log out");

                int choice;
                int.TryParse(Console.ReadLine(), out choice);

                try
                {
                    switch (choice)
                    {
                        case 1:
                            {
                                List<ToDoTask> tasks = taskService
                                    .ViewTasks()
                                    .Where(t => t.UserId == userId)
                                    .ToList();

                                if (tasks.Count == 0)
                                {
                                    Console.WriteLine("No tasks found.");
                                    break;
                                }

                                for (int i = 0; i < tasks.Count; i++)
                                {
                                    Console.WriteLine($@"
{i + 1}
Task Id : {tasks[i].TaskId}
Head : {tasks[i].TaskHead}
Description : {tasks[i].TaskDescription}
Date : {tasks[i].TaskDate}
Status : {(tasks[i].IsCompleted ? "Completed" : "Pending")}
");
                                }

                                Console.WriteLine("Enter task index to mark complete (0 to skip):");

                                int index;
                                int.TryParse(Console.ReadLine(), out index);

                                if (index > 0 && index <= tasks.Count)
                                {
                                    if (taskService.CompleteTask(tasks[index - 1].TaskId))
                                    {
                                        Console.WriteLine("Task marked complete.");
                                    }
                                }

                                break;
                            }

                        case 2:
                            {
                                Console.WriteLine("Enter task heading:");
                                string taskHead = Console.ReadLine();

                                Console.WriteLine("Enter task description:");
                                string taskDesc = Console.ReadLine();

                                Console.WriteLine("Enter task date:");
                                string dateInput = Console.ReadLine();

                                DateOnly taskDate;

                                if (!DateOnly.TryParse(dateInput, out taskDate))
                                {
                                    Console.WriteLine("Invalid date.");
                                    break;
                                }

                                Console.WriteLine(@"
1.Daily
2.Weekly
3.Monthly
4.Yearly");

                                int recurrenceChoice;
                                int.TryParse(Console.ReadLine(), out recurrenceChoice);

                                if (taskService.AddTask(
                                    taskHead,
                                    taskDesc,
                                    taskDate,
                                    (TaskRecurrenceOptions)recurrenceChoice,
                                    userId))
                                {
                                    Console.WriteLine("Task Added.");
                                }
                                else
                                {
                                    Console.WriteLine("Past dates are not allowed.");
                                }

                                break;
                            }

                        case 3:
                            {
                                Console.WriteLine("Enter Task Id:");

                                Guid taskId;
                                Guid.TryParse(Console.ReadLine(), out taskId);

                                Console.WriteLine("Enter Updated Heading:");
                                string taskHead = Console.ReadLine();

                                Console.WriteLine("Enter Updated Description:");
                                string taskDesc = Console.ReadLine();

                                Console.WriteLine("Enter Updated Date:");
                                DateOnly taskDate;

                                if (!DateOnly.TryParse(Console.ReadLine(), out taskDate))
                                {
                                    Console.WriteLine("Invalid date.");
                                    break;
                                }

                                Console.WriteLine(@"
1.Daily
2.Weekly
3.Monthly
4.Yearly");

                                int recurrenceChoice;
                                int.TryParse(Console.ReadLine(), out recurrenceChoice);

                                if (taskService.UpdateTask(
                                    taskId,
                                    taskHead,
                                    taskDesc,
                                    taskDate,
                                    (TaskRecurrenceOptions)recurrenceChoice))
                                {
                                    Console.WriteLine("Task Updated.");
                                }
                                else
                                {
                                    Console.WriteLine("Update Failed.");
                                }

                                break;
                            }

                        case 4:
                            {
                                Console.WriteLine("Enter Task Id:");

                                Guid taskId;
                                Guid.TryParse(Console.ReadLine(), out taskId);

                                if (taskService.DeleteTask(taskId))
                                {
                                    Console.WriteLine("Task Deleted.");
                                }
                                else
                                {
                                    Console.WriteLine("Delete Failed.");
                                }

                                break;
                            }

                        case 5:
                            {
                                isLoggedIn = false;
                                break;
                            }

                        default:
                            {
                                Console.WriteLine("Invalid Choice.");
                                break;
                            }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error : {ex.Message}");
                }
            }
        }
    }
}