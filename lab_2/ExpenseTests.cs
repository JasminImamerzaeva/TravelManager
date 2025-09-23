using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab_1;

namespace lab_2
{
    [TestClass]
    public class ExpenseTests
    {
        [TestMethod]
        public void Constructor_SetsPropertiesCorrectly()
        {
            // Проверяем, что конструктор корректно инициализирует свойства
            var expense = new Expense("Такси", 900m);
            Assert.AreEqual("Такси", expense.Description);
            Assert.AreEqual(900m, expense.Amount);
        }

        [TestMethod]
        public void Properties_Setters_ShouldUpdateValues()
        {
            // Проверяем, что сеттеры реально меняют значения свойств
            var e = new Expense("X", 1m);
            e.Description = "Обед";
            e.Amount = 250.50m;
            Assert.AreEqual("Обед", e.Description);
            Assert.AreEqual(250.50m, e.Amount);
        }

        [TestMethod]
        public void ToString_ShouldUsePipeSeparator_AndFormatAmount()
        {
            // Проверяем формат сериализации в строку: "Описание|Сумма"
            var e = new Expense("Отель", 1234.56m);
            var s = e.ToString();
            // Сравниваем с ожидаемым текстом (сумма форматируется по текущей культуре)
            var expected = $"Отель|{1234.56m.ToString()}";
            Assert.AreEqual(expected, s, "Строковое представление должно быть 'Описание|Сумма'.");
        }

        [TestMethod]
        public void FromString_ShouldParseValidLine()
        {
            // Проверяем, что корректная строка парсится обратно в объект
            var expectedAmount = 789.10m;
            var line = $"Еда|{expectedAmount.ToString()}";

            var e = Expense.FromString(line);

            Assert.AreEqual("Еда", e.Description);
            Assert.AreEqual(expectedAmount, e.Amount);
        }

        [TestMethod]
        public void RoundTrip_ToString_Then_FromString_ShouldPreserveData()
        {
            // Проверяем целостность данных при цикле сериализация→десериализация
            var original = new Expense("Транспорт", 345.67m);

            var serialized = original.ToString();          // в строку
            var restored = Expense.FromString(serialized); // обратно в объект

            Assert.AreEqual(original.Description, restored.Description);
            Assert.AreEqual(original.Amount, restored.Amount);
        }
    }
}
