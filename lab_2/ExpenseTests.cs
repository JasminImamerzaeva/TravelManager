using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab_1; // подключаем пространство имён с классом Expense

namespace lab_2
{
    [TestClass]
    public class ExpenseTests
    {
        [TestMethod]
        public void Constructor_SetsPropertiesCorrectly()
        {
            var expense = new Expense("Такси", 900m);

            Assert.AreEqual("Такси", expense.Description);
            Assert.AreEqual(900m, expense.Amount);
        }

        [TestMethod]
        public void Constructor_ZeroAmount_Allowed()
        {
            var expense = new Expense("Бесплатный трансфер", 0m);

            Assert.AreEqual(0m, expense.Amount);
        }

        [TestMethod]
        public void Constructor_NegativeAmount_AllowedOrHandled()
        {
            var expense = new Expense("Возврат", -500m);

            Assert.AreEqual(-500m, expense.Amount);
        }
    }
}
