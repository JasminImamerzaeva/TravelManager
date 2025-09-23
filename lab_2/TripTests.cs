using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab_1; // Trip, Expense

namespace lab_2
{
    /// <summary>
    /// Тесты бизнес-логики Trip без всплывающих окон.
    /// Важно: вызываем Trip.AddExpense с showNotification:false, чтобы не открывался MessageBox.
    /// </summary>
    [TestClass]
    public class TripTests
    {
        private Trip trip;

        [TestInitialize]
        public void Setup()
        {
            // Готовим типовую поездку перед КАЖДЫМ тестом
            trip = new Trip("Париж", DateTime.Today, DateTime.Today.AddDays(7), 50000m);
        }

        [TestMethod]
        public void Constructor_SetsPropertiesCorrectly()
        {
            // Проверяем, что конструктор заполнил все поля корректно
            Assert.AreEqual("Париж", trip.Destination);
            Assert.AreEqual(DateTime.Today, trip.StartDate);
            Assert.AreEqual(DateTime.Today.AddDays(7), trip.EndDate);
            Assert.AreEqual(50000m, trip.Budget);

            // Коллекция расходов должна быть инициализирована и пустой
            Assert.IsNotNull(trip.Expenses);
            Assert.AreEqual(0, trip.Expenses.Count);
        }

        [TestMethod]
        public void AddExpense_AddsExpenseToList_WithoutUI()
        {
            // Добавляем расход через публичный метод, отключив показ MessageBox
            trip.AddExpense(new Expense("Отель", 12000m), false);

            // Проверяем факт добавления и корректность данных
            Assert.AreEqual(1, trip.Expenses.Count);
            Assert.AreEqual("Отель", trip.Expenses[0].Description);
            Assert.AreEqual(12000m, trip.Expenses[0].Amount);
        }

        [TestMethod]
        public void CalculateTotalExpenses_ReturnsCorrectSum()
        {
            // Два расхода: 15000 и 3000 → всего 18000
            trip.AddExpense(new Expense("Отель", 15000m), showNotification: false);
            trip.AddExpense(new Expense("Транспорт", 3000m), showNotification: false);

            var total = trip.CalculateTotalExpenses();

            // Проверяем сумму
            Assert.AreEqual(18000m, total);
        }

        [TestMethod]
        public void RemainingBudget_ReturnsCorrectValue()
        {
            // Расходы: 5000 + 7000 = 12000 → остаток 50000 - 12000 = 38000
            trip.AddExpense(new Expense("Еда", 5000m), false);
            trip.AddExpense(new Expense("Развлечения", 7000m), false);

            var remaining = trip.RemainingBudget();

            Assert.AreEqual(38000m, remaining); // 50000 - (5000+7000)
        }

        [TestMethod]
        public void RemainingBudget_WhenOverBudget_ReturnsNegative()
        {
            // Один расход на 60000 при бюджете 50000 → остаток -10000
            trip.AddExpense(new Expense("Роскошный отель", 60000m), showNotification: false);

            var remaining = trip.RemainingBudget();

            Assert.AreEqual(-10000m, remaining);
        }

        [TestMethod]
        public void RemainingBudget_WithoutExpenses_EqualsFullBudget()
        {
            // Если расходов нет, остаток равен полному бюджету
            var remaining = trip.RemainingBudget();

            Assert.AreEqual(trip.Budget, remaining);
        }
    }
}
