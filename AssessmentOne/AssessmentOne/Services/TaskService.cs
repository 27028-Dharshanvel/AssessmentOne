using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssessmentOne.Repository;
using AssessmentOne.Models;

namespace AssessmentOne.Services
{
    internal class TaskService
    {
        private ITaskRepository taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            this.taskRepository = taskRepository;
        }

        public bool AddTask(string taskhead, string taskdesc, DateOnly taskdate,TaskRecurrenceOptions recurrence, Guid userId)
        {
            ToDoTask task = new ToDoTask();
            task.TaskId = new Guid();
            task.TaskHead = taskhead;
            task.TaskDescription= taskdesc;
            task.TaskDate = taskdate;
            task.TaskReccurence = recurrence;
            task.UserId = userId;
            taskRepository.AddTask(task);
            return true;
        }

        public List<ToDoTask> ViewTasks()
        {
            return taskRepository.ViewTasks();
        }
    }
}
