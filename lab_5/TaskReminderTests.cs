using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab_1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace lab_5
{
    [TestClass]
    public class TaskReminderTests
    {
        [TestMethod]
        public void IsUpcoming_ShouldReturnTrueIfWithinRange()
        {
            // Arrange
            var task = new TaskReminder("Сдать документы", DateTime.Now.AddDays(2));

            // Act
            bool result = task.IsUpcoming(3);

            // Assert
            Assert.IsTrue(result, "Ожидалось, что задача попадёт в список предстоящих.");
        }

        [TestMethod]
        public void IsUpcoming_ShouldReturnFalseIfOutsideRange()
        {
            // Arrange
            var task = new TaskReminder("Подготовить маршрут", DateTime.Now.AddDays(10));

            // Act
            bool result = task.IsUpcoming(3);

            // Assert
            Assert.IsFalse(result, "Ожидалось, что задача не попадёт в список предстоящих.");
        }

        [TestMethod]
        public void IsOverdue_ShouldReturnTrueIfPastDeadline()
        {
            // Arrange
            var task = new TaskReminder("Оплатить тур", DateTime.Now.AddDays(-1));

            // Act
            bool result = task.IsOverdue();

            // Assert
            Assert.IsTrue(result, "Ожидалось, что задача будет просрочена.");
        }

        [TestMethod]
        public void IsOverdue_ShouldReturnFalseIfDeadlineInFuture()
        {
            // Arrange
            var task = new TaskReminder("Забронировать отель", DateTime.Now.AddDays(5));

            // Act
            bool result = task.IsOverdue();

            // Assert
            Assert.IsFalse(result, "Ожидалось, что задача не будет просрочена.");
        }

        [TestMethod]
        public void ToString_ShouldReturnCorrectFormat()
        {
            // Arrange
            var task = new TaskReminder("Купить билеты", new DateTime(2025, 12, 15));

            // Act
            string result = task.ToString();

            // Assert
            Assert.AreEqual("Купить билеты|15.12.2025", result, "Строковое представление задачи некорректно.");
        }

        [TestMethod]
        public void FromString_ShouldCreateCorrectTaskReminder()
        {
            // Arrange
            string input = "Собрать чемодан|2025-11-01";

            // Act
            TaskReminder task = TaskReminder.FromString(input);

            // Assert
            Assert.AreEqual("Собрать чемодан", task.Description);
            Assert.AreEqual(new DateTime(2025, 11, 1), task.DueDate);
        }
    }
}
