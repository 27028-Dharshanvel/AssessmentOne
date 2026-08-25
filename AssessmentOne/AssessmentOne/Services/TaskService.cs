using AssessmentOne.Models;
using AssessmentOne.Repository;

namespace AssessmentOne.Services
{
    internal class TaskService
    {
        private ITaskRepository taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            this.taskRepository = taskRepository;
        }

        public bool IsValidTaskDate(DateOnly taskDate)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

            return taskDate >= today;
        }

        public bool AddTask(
            string taskhead,
            string taskdesc,
            DateOnly taskdate,
            TaskRecurrenceOptions recurrence,
            Guid userId)
        {
            try
            {
                if (!IsValidTaskDate(taskdate))
                {
                    return false;
                }

                ToDoTask task = new ToDoTask();

                task.TaskId = Guid.NewGuid();
                task.TaskHead = taskhead;
                task.TaskDescription = taskdesc;
                task.TaskDate = taskdate;
                task.TaskReccurence = recurrence;
                task.UserId = userId;
                task.IsCompleted = false;

                taskRepository.AddTask(task);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<ToDoTask> ViewTasks()
        {
            try
            {
                return taskRepository.ViewTasks();
            }
            catch
            {
                return new List<ToDoTask>();
            }
        }

        public bool UpdateTask(
            Guid taskId,
            string taskHead,
            string taskDesc,
            DateOnly taskDate,
            TaskRecurrenceOptions recurrence)
        {
            try
            {
                if (!IsValidTaskDate(taskDate))
                {
                    return false;
                }

                List<ToDoTask> tasks = taskRepository.ViewTasks();

                ToDoTask oldTask =
                    tasks.FirstOrDefault(t => t.TaskId == taskId);

                if (oldTask == null)
                {
                    return false;
                }

                ToDoTask newTask = new ToDoTask
                {
                    TaskId = oldTask.TaskId,
                    UserId = oldTask.UserId,
                    IsCompleted = oldTask.IsCompleted,
                    TaskHead = taskHead,
                    TaskDescription = taskDesc,
                    TaskDate = taskDate,
                    TaskReccurence = recurrence
                };

                taskRepository.UpdateTask(oldTask, newTask);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteTask(Guid taskId)
        {
            try
            {
                List<ToDoTask> tasks = taskRepository.ViewTasks();

                ToDoTask task =
                    tasks.FirstOrDefault(t => t.TaskId == taskId);

                if (task == null)
                {
                    return false;
                }

                taskRepository.DeleteTask(task);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CompleteTask(Guid taskId)
        {
            try
            {
                List<ToDoTask> tasks = taskRepository.ViewTasks();

                ToDoTask oldTask =
                    tasks.FirstOrDefault(t => t.TaskId == taskId);

                if (oldTask == null)
                {
                    return false;
                }

                ToDoTask newTask = new ToDoTask
                {
                    TaskId = oldTask.TaskId,
                    UserId = oldTask.UserId,
                    TaskHead = oldTask.TaskHead,
                    TaskDescription = oldTask.TaskDescription,
                    TaskDate = oldTask.TaskDate,
                    TaskReccurence = oldTask.TaskReccurence,
                    IsCompleted = true
                };

                taskRepository.UpdateTask(oldTask, newTask);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}