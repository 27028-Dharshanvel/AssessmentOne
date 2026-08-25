using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssessmentOne.Repository
{
    internal interface ITaskRepository
    {
        public void AddTask(Task task);
        public List<Task> ViewTasks();

        public void DeleteTask(Task task);
        public void UpdateTask(Task oldtask, Task newtask);

    }
}
