using lab_1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace lab_5
{
    /// <summary>
    /// Юнит-тесты для класса TaskReminder (логика дат/форматов).
    /// </summary>
    [TestClass]
    public class TaskReminderTests
    {
        [TestMethod]
        public void IsUpcoming_ShouldReturnTrueIfWithinRange()
        {
            // Arrange: дедлайн через 2 дня
            var task = new TaskReminder("Сдать документы", DateTime.Now.AddDays(2));

            // Act: порог уведомления 3 дня
            bool result = task.IsUpcoming(3);

            // Assert: должно считаться «скоро»
            Assert.IsTrue(result, "Ожидалось, что задача попадёт в список предстоящих.");
        }

        [TestMethod]
        public void IsUpcoming_ShouldReturnFalseIfOutsideRange()
        {
            // Arrange: дедлайн далеко — через 10 дней
            var task = new TaskReminder("Подготовить маршрут", DateTime.Now.AddDays(10));

            // Act: порог уведомления 3 дня
            bool result = task.IsUpcoming(3);

            // Assert: не «скоро»
            Assert.IsFalse(result, "Ожидалось, что задача не попадёт в список предстоящих.");
        }

        [TestMethod]
        public void IsOverdue_ShouldReturnTrueIfPastDeadline()
        {
            // Arrange: дедлайн был вчера
            var task = new TaskReminder("Оплатить тур", DateTime.Now.AddDays(-1));

            // Act
            bool result = task.IsOverdue();

            // Assert: просрочено
            Assert.IsTrue(result, "Ожидалось, что задача будет просрочена.");
        }

        [TestMethod]
        public void IsOverdue_ShouldReturnFalseIfDeadlineInFuture()
        {
            // Arrange: дедлайн впереди — через 5 дней
            var task = new TaskReminder("Забронировать отель", DateTime.Now.AddDays(5));

            // Act
            bool result = task.IsOverdue();

            // Assert: не просрочено
            Assert.IsFalse(result, "Ожидалось, что задача не будет просрочена.");
        }

        [TestMethod]
        public void ToString_ShouldReturnCorrectFormat()
        {
            // Arrange: фиксированная дата, чтобы тест был детерминированным
            var task = new TaskReminder("Купить билеты", new DateTime(2025, 12, 15));

            // Act: строковое представление (описание|дд.ММ.гггг)
            string result = task.ToString();

            // Assert: формат точный
            Assert.AreEqual("Купить билеты|15.12.2025", result, "Строковое представление задачи некорректно.");
        }

        [TestMethod]
        public void FromString_ShouldCreateCorrectTaskReminder()
        {
            // Arrange: входная строка (описание|дата)
            string input = "Собрать чемодан|2025-11-01"; // DateTime.Parse поддерживает ISO-формат

            // Act: восстановление объекта из строки
            TaskReminder task = TaskReminder.FromString(input);

            // Assert: поля разобрались правильно
            Assert.AreEqual("Собрать чемодан", task.Description);
            Assert.AreEqual(new DateTime(2025, 11, 1), task.DueDate);
        }
    }
}
