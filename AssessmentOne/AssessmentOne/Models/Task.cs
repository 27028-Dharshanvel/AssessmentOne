using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssessmentOne.Models
{
    internal class Task
    {
        public Guid TaskId { get; set; }

        public string TaskName { get; set; } = string.Empty;

        public string TaskDescription { get; set; } = string.Empty;

        public Enum TaskReccurence { get; set; }

        public bool isCompleted = false;

        public Task Clone()
        {
            return new Task
            {
                TaskId = TaskId,
                TaskName = TaskName,
                TaskDescription = TaskDescription,
                TaskReccurence = TaskReccurence,
                isCompleted = isCompleted
            };
        }
    }
}
