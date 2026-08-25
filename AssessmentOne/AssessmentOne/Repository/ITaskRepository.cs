using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Models;

namespace AssessmentOne.Repository
{
    internal interface ITaskRepository
    {
        public void AddTask(ToDoTask task);
        public List<ToDoTask> ViewTasks();

        public void DeleteTask(ToDoTask task);
        public void UpdateTask(ToDoTask oldtask, ToDoTask newtask);

    }
}
