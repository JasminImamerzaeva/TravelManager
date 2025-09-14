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

            var trip = new Trip("Париж", DateTime.Now, DateTime.Now.AddDays(5), 50000m);
            trip.LoadData(); // <--- загружаем

            Application.ApplicationExit += (s, e) => trip.SaveData(); // <--- сохраняем на выходе

            Application.Run(new TripForm(trip));
        }

    }
}
