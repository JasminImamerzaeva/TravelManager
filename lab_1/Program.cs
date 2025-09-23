using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab_1
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var trip = new Trip("Париж", DateTime.Now, DateTime.Now.AddDays(5), 50000m); // Создаём поездку: пункт назначения, даты, общий бюджет.
            trip.LoadData(); // Загружаем расходы и задачи из файлов перед запуском формы.

            Application.ApplicationExit += (s, e) => trip.SaveData();  // При закрытии приложения сохраняем текущие данные (расходы, задачи, настройки уведомлений).

            Application.Run(new TripForm(trip)); // Передаём объект поездки в форму
        }

    }
}
