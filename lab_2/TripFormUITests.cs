using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab_1;
using System.Windows.Forms; // подключение классов из основного проекта

namespace lab_2
{
    [TestClass]
    public class TripFormUITests
    {
        private TripForm form;
        private Trip trip;

        [TestInitialize]
        public void Setup()
        {
            trip = new Trip("Тест", DateTime.Today, DateTime.Today.AddDays(5), 10000m);
            form = new TripForm(trip);
            form.Show();
        }

        [TestCleanup]
        public void Cleanup()
        {
            form.Dispose();
        }

        [TestMethod]
        public void AddExpenseButton_IsVisibleAndEnabled()
        {
            var button = GetControl<Button>(form, "addExpenseButton");

            Assert.IsNotNull(button);
            Assert.IsTrue(button.Visible);
            Assert.IsTrue(button.Enabled);
        }

        [TestMethod]
        public void DisplayDetailsButton_IsVisibleAndEnabled()
        {
            var button = GetControl<Button>(form, "displayDetailsButton");

            Assert.IsNotNull(button);
            Assert.IsTrue(button.Visible);
            Assert.IsTrue(button.Enabled);
        }

        [TestMethod]
        public void AddExpenseButton_Click_DoesNotThrow()
        {
            var button = GetControl<Button>(form, "addExpenseButton");

            // Имитация клика
            button.PerformClick();

            // Проверка — без исключений
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void DisplayDetailsButton_Click_DoesNotThrow()
        {
            var button = GetControl<Button>(form, "displayDetailsButton");

            button.PerformClick();

            Assert.IsTrue(true);
        }

        // Вспомогательный метод для доступа к private полям
        private T GetControl<T>(Form form, string fieldName) where T : Control
        {
            var field = typeof(TripForm).GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return field?.GetValue(form) as T;
        }
    }
}
