using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_1
{
    // Модель задачи со сроком для напоминаний.
    public class TaskReminder
    {
        public string Description { get; set; } // Текст задачи (что нужно сделать)
        public DateTime DueDate { get; set; }   // Срок выполнения (дата/время дедлайна)

        // Создание задачи: запоминаем текст и срок.
        public TaskReminder(string description, DateTime dueDate)
        {
            Description = description;
            DueDate = dueDate;
        }

        // Возвращает true, если срок ещё впереди И наступит в ближайшие daysBefore дней.
        public bool IsUpcoming(int daysBefore) //
        {
            return DueDate > DateTime.Now && DueDate <= DateTime.Now.AddDays(daysBefore);
        }

        // Возвращает true, если срок уже прошёл (т.е. задача просрочена).
        public bool IsOverdue() //
        {
            return DueDate < DateTime.Now;
        }

        // Представление для сохранения строки в tasks.txt: "Описание|ДД.ММ.ГГГГ".
        public override string ToString()
        {
            return $"{Description}|{DueDate:dd.MM.yyyy}";
        }

        // Восстановление объекта из строки файла tasks.txt.
        // Ожидаем формат "Описание|ДД.ММ.ГГГГ".
        public static TaskReminder FromString(string line)
        {
            var parts = line.Split('|');                          // Разделяем описание и дату
            return new TaskReminder(parts[0], DateTime.Parse(parts[1])); // Создаём задачу из двух частей
        }
    }
}
