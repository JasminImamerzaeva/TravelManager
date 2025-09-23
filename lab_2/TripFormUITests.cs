using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab_1;
using System.Windows.Forms; // подключение классов из основного проекта

namespace lab_2
{
    /// <summary>
    /// Небольшие UI-тесты формы TripForm:
    /// проверяем, что ключевые кнопки видимы/активны и обработчики кликов не падают.
    /// </summary>
    [TestClass]
    public class TripFormUITests
    {
        private TripForm form;
        private Trip trip;

        [TestInitialize]
        public void Setup()
        {
            // Создаём тестовую поездку и саму форму
            trip = new Trip("Тест", DateTime.Today, DateTime.Today.AddDays(5), 10000m);
            form = new TripForm(trip);

            // Показываем форму, чтобы у элементов были дескрипторы и корректное состояние
            form.Show();
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Корректно освобождаем ресурсы формы после каждого теста
            form.Dispose();
        }

        [TestMethod]
        public void AddExpenseButton_IsVisibleAndEnabled()
        {
            // Находим приватную кнопку "Добавить расход" рефлексией
            var button = GetControl<Button>(form, "addExpenseButton");

            // Кнопка существует, видима и доступна для клика
            Assert.IsNotNull(button);
            Assert.IsTrue(button.Visible);
            Assert.IsTrue(button.Enabled);
        }

        [TestMethod]
        public void DisplayDetailsButton_IsVisibleAndEnabled()
        {
            // Аналогично проверяем кнопку "Показать детали"
            var button = GetControl<Button>(form, "displayDetailsButton");

            Assert.IsNotNull(button);
            Assert.IsTrue(button.Visible);
            Assert.IsTrue(button.Enabled);
        }

        [TestMethod]
        public void AddExpenseButton_Click_DoesNotThrow()
        {
            // Берём кнопку "Добавить расход"
            var button = GetControl<Button>(form, "addExpenseButton");

            // Имитация клика — важно, что обработчик не должен бросать исключения
            button.PerformClick();

            // Если исключений не было — тест пройден
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void DisplayDetailsButton_Click_DoesNotThrow()
        {
            // Берём кнопку "Показать детали"
            var button = GetControl<Button>(form, "displayDetailsButton");

            // Жмём и убеждаемся, что обработчик не падает
            button.PerformClick();

            Assert.IsTrue(true);
        }

        // Вспомогательный метод: через рефлексию достаём приватное поле формы по имени
        private T GetControl<T>(Form form, string fieldName) where T : Control
        {
            var field = typeof(TripForm).GetField(
                fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            return field?.GetValue(form) as T;
        }
    }
}
