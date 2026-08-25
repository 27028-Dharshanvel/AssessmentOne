
using AssessmentOne.Models;

namespace AssessmentOne.Repository
{
    internal interface ITaskRepository
    {
        public void AddTask(ToDoTask task);
        public List<ToDoTask> ViewTasks();

        public void SaveTasks(List<ToDoTask> tasks);
        public void DeleteTask(ToDoTask task);
        public void UpdateTask(ToDoTask oldtask, ToDoTask newtask);

    }
}
