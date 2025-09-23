using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace lab_1
{
    public class Trip
    {
        // Название направления поездки (куда едем)
        public string Destination { get; set; }
        // Дата начала поездки
        public DateTime StartDate { get; set; }
        // Дата окончания поездки
        public DateTime EndDate { get; set; }
        // Общий бюджет поездки
        public decimal Budget { get; set; }
        // Список расходов, добавленных пользователем
        public List<Expense> Expenses { get; set; }
        // Список задач со сроками (для напоминаний)
        public List<TaskReminder> Tasks { get; set; }
        // За сколько дней до срока показывать напоминания
        public int NotificationDays { get; set; } = 3; // по умолчанию 3 дня

        // Создание объекта поездки: задаём базовые параметры и подготавливаем списки
        public Trip(string destination, DateTime startDate, DateTime endDate, decimal budget)
        {
            Destination = destination;
            StartDate = startDate;
            EndDate = endDate;
            Budget = budget;
            Expenses = new List<Expense>();
            Tasks = new List<TaskReminder>();
        }

        // Добавление расхода в список + мгновенное уведомление пользователю
        public void AddExpense(Expense expense)
        {
            Expenses.Add(expense);
            MessageBox.Show($"Расход добавлен: {expense.Amount} на {expense.Description}.");
        }

        public void AddExpense(Expense expense, bool showNotification)
        {
            Expenses.Add(expense);
            if (showNotification)
            {
                MessageBox.Show($"Расход добавлен: {expense.Amount} на {expense.Description}.");
            }
        }

        // Подсчёт общей суммы всех расходов
        public decimal CalculateTotalExpenses()
        {
            return Expenses.Sum(e => e.Amount);
        }

        // Расчёт остатка бюджета: бюджет минус сумма расходов
        public decimal RemainingBudget()
        {
            return Budget - CalculateTotalExpenses();
        }

        // Краткая сводка по текущей поездке в виде MessageBox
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

        // Сохранение данных на диск:
        // 1) expenses.txt — один расход в строке (формат задаёт Expense.ToString())
        // 2) tasks.txt — первая строка хранит настройку NotificationDays,
        //    далее каждая строка — одна задача (формат задаёт TaskReminder.ToString())
        public void SaveData()
        {
            File.WriteAllLines("expenses.txt", Expenses.Select(e => e.ToString()));

            var taskLines = new List<string>
            {
                $"#NotificationDays={NotificationDays}" // служебная строка-настройка
            };
            taskLines.AddRange(Tasks.Select(t => t.ToString()));
            File.WriteAllLines("tasks.txt", taskLines);
        }

        // Загрузка данных с диска:
        // 1) считываем расходы из expenses.txt (пропуская пустые строки)
        // 2) считываем задачи и настройку NotificationDays из tasks.txt
        public void LoadData()
        {
            if (File.Exists("expenses.txt"))
                Expenses = File.ReadAllLines("expenses.txt")
                               .Where(line => !string.IsNullOrWhiteSpace(line)) // игнорируем пустые строки
                               .Select(Expense.FromString)                      // парсим строку в Expense
                               .ToList();

            if (File.Exists("tasks.txt"))
            {
                var lines = File.ReadAllLines("tasks.txt");
                Tasks.Clear();

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue; // пропускаем пустые

                    // Если строка — это настройка напоминаний, обновляем NotificationDays
                    if (line.StartsWith("#NotificationDays="))
                    {
                        var value = line.Replace("#NotificationDays=", "").Trim();
                        if (int.TryParse(value, out int days))
                            NotificationDays = days; // корректно парсится — сохраняем
                        continue;
                    }

                    // Иначе — это обычная задача
                    Tasks.Add(TaskReminder.FromString(line));
                }
            }
        }
    }
}
