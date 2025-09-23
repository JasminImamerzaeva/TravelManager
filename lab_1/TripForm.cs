using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace lab_1
{
    using System;
    using System.Windows.Forms;

    public partial class TripForm : Form
    {
        private Trip trip;                          // Текущая поездка (данные и логика)
        private Button addExpenseButton;            // Кнопка добавления расхода
        private Button displayDetailsButton;        // Кнопка показа сводки по поездке

        public TripForm(Trip trip)
        {
            InitializeComponent();
            this.trip = trip;                       // Сохраняем ссылку на модель поездки
            this.Text = "Управление путешествием";
            this.Width = 310;
            this.Height = 230;

            CreateControls();                       // Создаём и размещаем элементы интерфейса

            // --- Автоматическое уведомление при запуске, если есть задачи со сроками ---
            var upcoming = trip.Tasks.Where(t => t.IsUpcoming(trip.NotificationDays)).ToList(); // Задачи, у которых срок наступит скоро
            var overdue = trip.Tasks.Where(t => t.IsOverdue()).ToList();                        // Просроченные задачи

            if (upcoming.Count > 0 || overdue.Count > 0)
            {
                string message = "";

                if (upcoming.Count > 0)
                {
                    // Список задач, срок которых близко
                    message += "Скоро истекают:\n" + string.Join("\n", upcoming.Select(t => $"- {t.Description} (до {t.DueDate.ToShortDateString()})")) + "\n\n";
                }
                if (overdue.Count > 0)
                {
                    // Список просроченных задач
                    message += "Просрочены:\n" + string.Join("\n", overdue.Select(t => $"- {t.Description} (до {t.DueDate.ToShortDateString()})"));
                }

                MessageBox.Show(message, "Автоматическое уведомление о задачах", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CreateControls()
        {
            // --- Кнопка: Добавить расход ---
            addExpenseButton = new Button
            {
                Location = new System.Drawing.Point(10, 20),
                Text = "Добавить расход",
                Size = new System.Drawing.Size(120, 25)
            };
            addExpenseButton.Click += (sender, e) =>
            {
                // Ввод описания расхода через стандартный InputBox
                var input = Microsoft.VisualBasic.Interaction.InputBox("Описание расхода:", "Добавить расход", "");
                if (!string.IsNullOrWhiteSpace(input))
                {
                    // Ввод суммы расхода
                    var amountStr = Microsoft.VisualBasic.Interaction.InputBox("Сумма:", "Добавить расход", "0");
                    if (decimal.TryParse(amountStr, out decimal amount))
                    {
                        // Проверка: сумма не должна быть отрицательной
                        if (amount < 0)
                        {
                            MessageBox.Show("Сумма не может быть отрицательной!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Проверка: нельзя превысить общий бюджет поездки
                        if (trip.CalculateTotalExpenses() + amount > trip.Budget)
                        {
                            MessageBox.Show("Невозможно добавить расход — превышен бюджет!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Всё ок — создаём расход и добавляем в поездку (покажется подтверждение)
                        var expense = new Expense(input, amount);
                        trip.AddExpense(expense);
                    }
                    else
                    {
                        // Некорректный ввод суммы (не число)
                        MessageBox.Show("Неверный формат суммы!");
                    }
                }
                // Если описание пустое — просто закрываем диалог без действий
            };

            // --- Кнопка: Показать детали поездки (бюджет, расходы, остаток) ---
            displayDetailsButton = new Button
            {
                Location = new System.Drawing.Point(140, 20),
                Text = "Показать детали",
                Size = new System.Drawing.Size(120, 25)
            };
            displayDetailsButton.Click += (sender, e) =>
            {
                trip.DisplayTripDetails(); // Показываем сводку через MessageBox
            };

            this.Controls.Add(addExpenseButton);
            this.Controls.Add(displayDetailsButton);

            // --- Кнопка: Добавить задачу со сроком ---
            var addTaskButton = new Button
            {
                Location = new System.Drawing.Point(10, 60),
                Text = "Добавить задачу",
                Size = new System.Drawing.Size(120, 25)
            };
            addTaskButton.Click += (sender, e) =>
            {
                // Ввод описания задачи
                var description = Microsoft.VisualBasic.Interaction.InputBox("Описание задачи:", "Добавить задачу", "");
                if (!string.IsNullOrWhiteSpace(description))
                {
                    // Ввод срока задачи (ожидаем дату)
                    var dateInput = Microsoft.VisualBasic.Interaction.InputBox("Срок (дд.мм.гггг):", "Добавить задачу", DateTime.Now.AddDays(3).ToShortDateString());
                    if (DateTime.TryParse(dateInput, out DateTime dueDate))
                    {
                        // Добавляем задачу в список
                        trip.Tasks.Add(new TaskReminder(description, dueDate));
                        MessageBox.Show("Задача добавлена!");
                    }
                    else
                    {
                        // Некорректная дата
                        MessageBox.Show("Некорректная дата.");
                    }
                }
            };

            // --- Кнопка: Проверить задачи ---
            var checkTasksButton = new Button
            {
                Location = new System.Drawing.Point(140, 60),
                Text = "Проверить задачи",
                Size = new System.Drawing.Size(120, 25)
            };
            checkTasksButton.Click += (sender, e) =>
            {

                if (trip.Tasks.Count == 0)
                {
                    // Если задач нет — говорим об этом
                    MessageBox.Show("Нет добавленных задач.", "Уведомления о задачах", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Формируем перечень всех задач с пометками статуса
                string message = "Все задачи:\n";

                foreach (var task in trip.Tasks)
                {
                    string status = "";
                    if (task.IsOverdue())
                        status = "  [Просрочена]";
                    else if (task.IsUpcoming(trip.NotificationDays))
                        status = "  [Скоро истекает]";

                    message += $"- {task.Description} (до {task.DueDate.ToShortDateString()}) {status}\n";
                }

                MessageBox.Show(message, "Все задачи", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            this.Controls.Add(addTaskButton);
            this.Controls.Add(checkTasksButton);

            // --- Кнопка: Настроить уведомления (за сколько дней предупреждать) ---
            var settingsButton = new Button
            {
                Location = new System.Drawing.Point(10, 100),
                Text = "Настроить уведомления",
                Size = new System.Drawing.Size(180, 25)
            };

            settingsButton.Click += (sender, e) =>
            {
                // Показываем текущее значение и просим ввести новое
                string prompt = $"Текущее значение: {trip.NotificationDays} дней\n\nВведите новое значение:";
                var input = Microsoft.VisualBasic.Interaction.InputBox(prompt, "Настройка уведомлений", trip.NotificationDays.ToString());

                // Проверяем, что введено целое неотрицательное число
                if (int.TryParse(input, out int days) && days >= 0)
                {
                    trip.NotificationDays = days; // Сохраняем настройку в объекте поездки
                    MessageBox.Show($"Уведомления настроены: за {days} дней до срока.", "Готово");
                }
                else
                {
                    MessageBox.Show("Введите корректное неотрицательное число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            this.Controls.Add(settingsButton);

            // --- Кнопка: Сбросить данные (расходы, задачи, настройку уведомлений и файлы) ---
            var resetDataButton = new Button
            {
                Location = new System.Drawing.Point(10, 140),
                Text = "Сбросить данные",
                Size = new System.Drawing.Size(230, 25)
            };
            resetDataButton.Click += (sender, e) =>
            {
                // Подтверждение действия
                var confirm = MessageBox.Show("Вы уверены, что хотите сбросить все данные?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    // Чистим всё в памяти
                    trip.Expenses.Clear();
                    trip.Tasks.Clear();
                    trip.NotificationDays = 3; // Возвращаем значение по умолчанию

                    // Удаляем файлы сохранений, если они есть
                    if (System.IO.File.Exists("expenses.txt"))
                        System.IO.File.Delete("expenses.txt");

                    if (System.IO.File.Exists("tasks.txt"))
                        System.IO.File.Delete("tasks.txt");

                    MessageBox.Show("Все данные сброшены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            this.Controls.Add(resetDataButton);
        }
    }

}
