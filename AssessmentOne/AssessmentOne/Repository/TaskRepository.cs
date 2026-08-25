using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Models;

namespace AssessmentOne.Repository
{
    internal class TaskRepository : ITaskRepository
    {
        private List<ToDoTask> tasks = new List<ToDoTask>();
        public void AddTask(ToDoTask task)
        {
            tasks.Add(task);
        }

        public void DeleteTask(ToDoTask task)
        {
            tasks.Remove(task);
        }

        public void SaveTasks(List<ToDoTask> tasks)
        {
            throw new NotImplementedException();
        }

        public void UpdateTask(ToDoTask oldtask,ToDoTask newtask)
        {
            tasks.Remove(oldtask);
            tasks.Add(newtask);
        }

        public List<ToDoTask> ViewTasks()
        {
            return tasks;
        }
    }
}
