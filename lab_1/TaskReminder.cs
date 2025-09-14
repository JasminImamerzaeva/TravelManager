using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_1
{
    public class TaskReminder
    {
        public string Description { get; set; }
        public DateTime DueDate { get; set; }

        public TaskReminder(string description, DateTime dueDate)
        {
            Description = description;
            DueDate = dueDate;
        }

        public bool IsUpcoming(int daysBefore)
        {
            return DueDate > DateTime.Now && DueDate <= DateTime.Now.AddDays(daysBefore);
        }

        public bool IsOverdue()
        {
            return DueDate < DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Description}|{DueDate:dd.MM.yyyy}";
        }

        public static TaskReminder FromString(string line)
        {
            var parts = line.Split('|');
            return new TaskReminder(parts[0], DateTime.Parse(parts[1]));
        }
    }
}
