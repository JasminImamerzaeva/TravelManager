using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab_1; // подключаем пространство имён с классом Trip

namespace lab_2
{
    [TestClass]
    public class TripTests
    {
        private Trip trip;

        [TestInitialize]
        public void Setup()
        {
            trip = new Trip("Париж", DateTime.Today, DateTime.Today.AddDays(7), 50000m);
        }

        [TestMethod]
        public void Constructor_SetsPropertiesCorrectly()
        {
            Assert.AreEqual("Париж", trip.Destination);
            Assert.AreEqual(DateTime.Today, trip.StartDate);
            Assert.AreEqual(DateTime.Today.AddDays(7), trip.EndDate);
            Assert.AreEqual(50000m, trip.Budget);
            Assert.IsNotNull(trip.Expenses);
            Assert.AreEqual(0, trip.Expenses.Count);
        }

        [TestMethod]
        public void AddExpense_AddsExpenseToList()
        {
            var expense = new Expense("Отель", 12000m);

            trip.AddExpense(expense);

            Assert.AreEqual(1, trip.Expenses.Count);
            Assert.AreEqual("Отель", trip.Expenses[0].Description);
            Assert.AreEqual(12000m, trip.Expenses[0].Amount);
        }

        [TestMethod]
        public void CalculateTotalExpenses_ReturnsCorrectSum()
        {
            trip.AddExpense(new Expense("Отель", 15000m));
            trip.AddExpense(new Expense("Транспорт", 3000m));

            var total = trip.CalculateTotalExpenses();

            Assert.AreEqual(18000m, total);
        }

        [TestMethod]
        public void RemainingBudget_ReturnsCorrectValue()
        {
            trip.AddExpense(new Expense("Еда", 5000m));
            trip.AddExpense(new Expense("Развлечения", 7000m));

            var remaining = trip.RemainingBudget();

            Assert.AreEqual(38000m, remaining);
        }

        [TestMethod]
        public void RemainingBudget_WhenOverBudget_ReturnsNegative()
        {
            trip.AddExpense(new Expense("Роскошный отель", 60000m));

            var remaining = trip.RemainingBudget();

            Assert.AreEqual(-10000m, remaining);
        }

        [TestMethod]
        public void RemainingBudget_WithoutExpenses_EqualsFullBudget()
        {
            var remaining = trip.RemainingBudget();

            Assert.AreEqual(trip.Budget, remaining);
        }
    }
}
