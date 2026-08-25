using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssessmentOne.Repository
{
    internal class TaskRepository : ITaskRepository
    {
        private List<Task> tasks = new List<Task>();
        public void AddTask(Task task)
        {
            tasks.Add(task);
        }

        public void DeleteTask(Task task)
        {
            tasks.Remove(task);
        }

        public void UpdateTask(Task oldtask, Task newtask)
        {
            tasks.Remove(oldtask);
            tasks.Add(newtask);
        }

        public List<Task> ViewTasks()
        {
            return tasks;
        }
    }
}
