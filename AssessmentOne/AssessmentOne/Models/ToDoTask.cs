using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssessmentOne.Models
{
    internal class ToDoTask
    {
        public ToDoTask()
        {
            
        }
        public Guid TaskId { get; set; }

        public string TaskHead { get; set; } = string.Empty;

        public string TaskDescription { get; set; } = string.Empty;

        public DateOnly TaskDate {  get; set; }

        public TaskRecurrenceOptions TaskReccurence { get; set; }

        public Guid UserId { get; set; }

        public bool IsCompleted = false;

        public ToDoTask Clone()
        {
            return new ToDoTask
            {
                TaskId = TaskId,
                TaskHead = TaskHead,
                TaskDescription = TaskDescription,
                TaskReccurence = TaskReccurence,
                IsCompleted = IsCompleted,
                UserId = UserId
            };
        }
    }
}
