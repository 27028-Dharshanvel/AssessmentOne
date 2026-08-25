using System.Text.Json;
using AssessmentOne.Models;
using AssessmentOne.Services;

namespace AssessmentOne.Repository
{
    internal class TaskPersistenceRepository : ITaskRepository
    {
        private readonly string _filePath = "tasks.json";

        private readonly JsonSerializerOptions _jsonOptions =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true,
                Converters = { new DateOnlyJsonConverter() }
            };

        public TaskPersistenceRepository()
        {
            if (!File.Exists(this._filePath))
            {
                SaveTasks(new List<ToDoTask>());
            }
        }

        public void AddTask(ToDoTask task)
        {
            var tasks = ViewTasks();

            tasks.Add(task);

            SaveTasks(tasks);
        }


        public void DeleteTask(ToDoTask task)
        {
            var tasks = ViewTasks();

            tasks.RemoveAll(t => t.TaskId == task.TaskId);

            SaveTasks(tasks);
        }


        public List<ToDoTask> ViewTasks()
        {
            try
            {
                if (!File.Exists(this._filePath))
                {
                    SaveTasks(new List<ToDoTask>());
                    return new List<ToDoTask>();
                }

                string json = File.ReadAllText(this._filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<ToDoTask>();
                }

                return JsonSerializer.Deserialize<List<ToDoTask>>
                (
                    json,
                    this._jsonOptions
                ) ?? new List<ToDoTask>();
            }
            catch (JsonException)
            {
                return new List<ToDoTask>();
            }
            catch (IOException)
            {
                return new List<ToDoTask>();
            }
        }

        public void SaveTasks(List<ToDoTask> tasks)
        {
            string json = JsonSerializer.Serialize
            (
                tasks,
                this._jsonOptions
            );

            File.WriteAllText(this._filePath, json);
        }

    
        public void UpdateTask(ToDoTask oldTask, ToDoTask newTask)
        {
            var tasks = ViewTasks();

            int index = tasks.FindIndex
            (
                t => t.TaskId == oldTask.TaskId
            );

            if (index == -1)
            {
                throw new InvalidOperationException("Task not found.");
            }

            // Preserve original ID
            newTask.TaskId = oldTask.TaskId;

            tasks[index] = newTask;

            SaveTasks(tasks);
        }
    }
}