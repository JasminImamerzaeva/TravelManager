using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace lab_1
{
    public class Trip
    {
        public string Destination { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Budget { get; set; }
        public List<Expense> Expenses { get; set; }
        public List<TaskReminder> Tasks { get; set; }
        public int NotificationDays { get; set; } = 3; // по умолчанию 3 дня

        public Trip(string destination, DateTime startDate, DateTime endDate, decimal budget)
        {
            Destination = destination;
            StartDate = startDate;
            EndDate = endDate;
            Budget = budget;
            Expenses = new List<Expense>();
            Tasks = new List<TaskReminder>();
        }

        public void AddExpense(Expense expense)
        {
            Expenses.Add(expense);
            MessageBox.Show($"Расход добавлен: {expense.Amount} на {expense.Description}.");
        }

        public decimal CalculateTotalExpenses()
        {
            return Expenses.Sum(e => e.Amount);
        }

        public decimal RemainingBudget()
        {
            return Budget - CalculateTotalExpenses();
        }

        public void DisplayTripDetails()
        {
            MessageBox.Show(
                $"Пункт назначения: {Destination}\n" +
                $"Срок: {StartDate.ToShortDateString()} – {EndDate.ToShortDateString()}\n" +
                $"Бюджет: {Budget} руб.\n" +
                $"Потрачено: {CalculateTotalExpenses()} руб.\n" +
                $"Остаток: {RemainingBudget()} руб.",
                "Информация о поездке",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public void SaveData()
        {
            File.WriteAllLines("expenses.txt", Expenses.Select(e => e.ToString()));

            var taskLines = new List<string>
            {
                $"#NotificationDays={NotificationDays}"
            };
            taskLines.AddRange(Tasks.Select(t => t.ToString()));
            File.WriteAllLines("tasks.txt", taskLines);
        }

        public void LoadData()
        {
            if (File.Exists("expenses.txt"))
                Expenses = File.ReadAllLines("expenses.txt")
                               .Where(line => !string.IsNullOrWhiteSpace(line))
                               .Select(Expense.FromString)
                               .ToList();

            if (File.Exists("tasks.txt"))
            {
                var lines = File.ReadAllLines("tasks.txt");
                Tasks.Clear();

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (line.StartsWith("#NotificationDays="))
                    {
                        var value = line.Replace("#NotificationDays=", "").Trim();
                        if (int.TryParse(value, out int days))
                            NotificationDays = days;
                        continue;
                    }

                    Tasks.Add(TaskReminder.FromString(line));
                }
            }
        }
    }
}
