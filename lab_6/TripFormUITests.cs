using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using lab_1;

namespace lab_6
{
    [TestClass]
    public class TripFormUITests
    {
        private Application app;
        private UIA3Automation automation;
        public TestContext TestContext { get; set; }
        private string appPath;


        [TestInitialize]
        public void Setup()
        {
            appPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\..\lab_1\bin\Debug\lab_1.exe");

            appPath = Path.GetFullPath(appPath);
            Assert.IsTrue(File.Exists(appPath), $"Файл не найден: {appPath}");

            if (File.Exists("expenses.txt")) File.Delete("expenses.txt");
            if (File.Exists("tasks.txt")) File.Delete("tasks.txt");

            if (TestContext.TestName != nameof(TC_TASK_004_NotificationOnStartup_ShouldShowMessage))
            {
                app = Application.Launch(appPath);
                automation = new UIA3Automation();
            }
        }





        [TestCleanup]
        public void Cleanup()
        {
            try
            {
                automation?.Dispose();
            }
            catch { /* ignore */ }

            try
            {
                if (app != null && !app.HasExited)
                    app.Close();
            }
            catch
            {
                try { app?.Kill(); } catch { /* ignore */ }
            }
        }


        // ===== ТЕСТЫ ИЗ ЛР3 =====

        [TestMethod]
        public void TC001_AddValidExpense_ShouldShowSuccessMessage()
        {
            var window = app.GetMainWindow(automation);

            var addButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить расход")).AsButton());
            addButton.Click();

            // Ввод описания
            var inputBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            inputBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Отель";
            ClickOk(inputBox);

            // Ввод суммы
            var amountBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            amountBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "10000";
            ClickOk(amountBox);

            // Проверяем сообщение
            var msgBox = GetMessageBox();
            string msgText = GetMessageBoxText(msgBox);
            Assert.IsTrue(msgText.Contains("Расход добавлен"), $"Ожидалось сообщение о добавлении, получили: {msgText}");
            ClickOk(msgBox);
        }

        [TestMethod]
        public void TC002_AddExpenseExceedingBudget_ShouldShowError()
        {
            var window = app.GetMainWindow(automation);

            var addButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить расход")).AsButton());
            addButton.Click();

            // Ввод описания
            var inputBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            inputBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "СуперОтель";
            ClickOk(inputBox);

            // Ввод слишком большой суммы
            var amountBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            amountBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "100000000";
            ClickOk(amountBox);

            // Проверяем сообщение
            var msgBox = GetMessageBox();
            string msgText = GetMessageBoxText(msgBox);
            Assert.IsTrue(msgText.Contains("превышен бюджет"), $"Ожидалось сообщение о превышении бюджета, получили: {msgText}");
            ClickOk(msgBox);
        }

        [TestMethod]
        public void TC003_AddExpenseWithInvalidAmount_ShouldShowError()
        {
            var window = app.GetMainWindow(automation);

            var addButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить расход")).AsButton());
            addButton.Click();

            // Ввод описания
            var inputBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            inputBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Транспорт";
            ClickOk(inputBox);

            // Ввод некорректной суммы
            var amountBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            amountBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "abc";
            ClickOk(amountBox);

            // Проверяем сообщение
            var msgBox = GetMessageBox();
            string msgText = GetMessageBoxText(msgBox);
            Assert.IsTrue(msgText.Contains("Неверный формат суммы"), $"Ожидалось сообщение о неверном формате суммы, получили: {msgText}");
            ClickOk(msgBox);
        }

        [TestMethod]
        public void TC004_AddExpenseWithEmptyDescription_ShouldNotAdd()
        {
            var window = app.GetMainWindow(automation);

            var addButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить расход")).AsButton());
            addButton.Click();

            // Нажимаем ОК сразу, не вводя описания
            var inputBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            ClickOk(inputBox);

            // Так как описание пустое — поле суммы даже не должно появиться.
            // Проверим, что НЕ появилось окно для ввода суммы
            Thread.Sleep(1000); // небольшая пауза на случай задержки
            var amountBox = GetInputBoxWindow("Добавить расход");
            Assert.IsNull(amountBox, "Окно суммы не должно появляться при пустом описании");
        }

        [TestMethod]
        public void TC006_CalculateTotalExpenses_ShouldBeCorrect()
        {
            var window = app.GetMainWindow(automation);

            // Добавляем первый расход 100
            var addButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить расход")).AsButton());
            addButton.Click();
            var inputBox1 = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            inputBox1.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Транспорт";
            ClickOk(inputBox1);
            var amountBox1 = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            amountBox1.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "100";
            ClickOk(amountBox1);
            var msg1 = GetMessageBox();
            ClickOk(msg1);

            // Добавляем второй расход 200
            addButton.Click();
            var inputBox2 = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            inputBox2.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Обед";
            ClickOk(inputBox2);
            var amountBox2 = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            amountBox2.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "200";
            ClickOk(amountBox2);
            var msg2 = GetMessageBox();
            ClickOk(msg2);

            // Открываем детали
            var detailsButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Показать детали")).AsButton());
            detailsButton.Click();

            var detailsMsg = GetMessageBox();
            string detailsText = GetMessageBoxText(detailsMsg);

            Assert.IsTrue(detailsText.Contains("Потрачено: 300"), $"Ожидалось 'Потрачено: 300', получили: {detailsText}");
            ClickOk(detailsMsg);
        }

        [TestMethod]
        public void TC007_RemainingBudget_ShouldBeCorrect()
        {
            var window = app.GetMainWindow(automation);

            // Добавляем расход 1000
            var addButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить расход")).AsButton());
            addButton.Click();
            var inputBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            inputBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Отель";
            ClickOk(inputBox);
            var amountBox = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            amountBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "1000";
            ClickOk(amountBox);
            var msg = GetMessageBox();
            ClickOk(msg);

            // Проверяем детали
            var detailsButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Показать детали")).AsButton());
            detailsButton.Click();

            var detailsMsg = GetMessageBox();
            string detailsText = GetMessageBoxText(detailsMsg);

            Assert.IsTrue(detailsText.Contains("Остаток: 49000"), $"Ожидалось 'Остаток: 49000', получили: {detailsText}");
            ClickOk(detailsMsg);
        }

        [TestMethod]
        public void TC008_DisplayTripDetails_ShouldContainAllInfo()
        {
            var window = app.GetMainWindow(automation);

            var detailsButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Показать детали")).AsButton());
            detailsButton.Click();

            var detailsMsg = GetMessageBox();
            string detailsText = GetMessageBoxText(detailsMsg);

            Assert.IsTrue(detailsText.Contains("Пункт назначения"), "В деталях должен быть пункт назначения");
            Assert.IsTrue(detailsText.Contains("Бюджет"), "В деталях должен быть бюджет");
            Assert.IsTrue(detailsText.Contains("Потрачено"), "В деталях должны быть расходы");
            Assert.IsTrue(detailsText.Contains("Остаток"), "В деталях должен быть остаток бюджета");

            ClickOk(detailsMsg);
        }

        [TestMethod]
        public void TC009_NoExpenses_ShouldShowFullBudget()
        {
            var window = app.GetMainWindow(automation);

            var detailsButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Показать детали")).AsButton());
            detailsButton.Click();

            var detailsMsg = GetMessageBox();
            string detailsText = GetMessageBoxText(detailsMsg);

            Assert.IsTrue(detailsText.Contains("Потрачено: 0"), "При отсутствии расходов сумма должна быть 0");
            Assert.IsTrue(detailsText.Contains("Остаток: 50000"), "При отсутствии расходов остаток должен равняться полному бюджету");

            ClickOk(detailsMsg);
        }

        // ===== ТЕСТЫ ИЗ ЛР5 =====

        [TestMethod]
        public void TC_TASK_001_AddTask_ShouldShowSuccessMessage()
        {
            var window = app.GetMainWindow(automation);

            // Нажимаем "Добавить задачу"
            var addTaskButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить задачу")).AsButton());
            addTaskButton.Click();

            // Вводим описание
            var descBox = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            descBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Купить билеты";
            ClickOk(descBox);

            // Вводим дату (через 2 дня)
            var dateBox = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            dateBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text =
                DateTime.Now.AddDays(2).ToShortDateString();
            ClickOk(dateBox);

            // Проверяем сообщение об успешном добавлении
            var msg = GetMessageBox();
            string msgText = GetMessageBoxText(msg);
            Assert.IsTrue(msgText.Contains("Задача добавлена"), $"Ожидалось сообщение 'Задача добавлена!', получили: {msgText}");
            ClickOk(msg);
        }

        [TestMethod]
        public void TC_TASK_002_AddTaskWithInvalidDate_ShouldShowError()
        {
            var window = app.GetMainWindow(automation);

            var addTaskButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить задачу")).AsButton());
            addTaskButton.Click();

            var descBox = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            descBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Неверная дата";
            ClickOk(descBox);

            var dateBox = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            dateBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "завтра";
            ClickOk(dateBox);

            var msg = GetMessageBox();
            string msgText = GetMessageBoxText(msg);
            Assert.IsTrue(msgText.Contains("Некорректная дата"), $"Ожидалось сообщение 'Некорректная дата', получили: {msgText}");
            ClickOk(msg);
        }

        [TestMethod]
        public void TC_TASK_003_CheckUpcomingTasks_ShouldShowInUpcomingList()
        {
            var window = app.GetMainWindow(automation);

            // Добавляем задачу через 2 дня
            var addTaskButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить задачу")).AsButton());
            addTaskButton.Click();
            var descBox = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            descBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Подготовить документы";
            ClickOk(descBox);
            var dateBox = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            dateBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text =
                DateTime.Now.AddDays(2).ToShortDateString();
            ClickOk(dateBox);
            var msg = GetMessageBox(); ClickOk(msg);

            // Проверяем задачи
            var checkButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Проверить задачи")).AsButton());
            checkButton.Click();

            var notifBox = GetMessageBox();
            string notifText = GetMessageBoxText(notifBox);

            // Проверяем, что задача отмечена как "Скоро истекает"
            Assert.IsTrue(notifText.Contains("[Скоро истекает]"),
                $"Ожидалось, что задача будет помечена как 'Скоро истекает', получили: {notifText}");

            ClickOk(notifBox);

        }
        [TestMethod]
        public void TC_TASK_004_NotificationOnStartup_ShouldShowMessage()
        {
            // Предусловие: записываем задачу, которая попадает под NotificationDays
            string taskLine = $"Срочная задача|{DateTime.Now.AddDays(1):dd.MM.yyyy}";
            File.WriteAllText("tasks.txt", taskLine);

            // Перезапускаем приложение, используя appPath из Setup
            app = Application.Launch(appPath);
            automation = new UIA3Automation();

            // Ловим именно то окно, где есть текст задачи
            var msgBox = GetAnyMessageBoxContaining("Срочная задача");
            string msgText = GetMessageBoxText(msgBox);

            Assert.IsTrue(msgText.Contains("Срочная задача"),
                $"Ожидалось уведомление о задаче, получили: {msgText}");

            ClickOk(msgBox);
        }





        [TestMethod]
        public void TC_TASK_005_ChangeNotificationDays_ShouldShowConfirmation()
        {
            var window = app.GetMainWindow(automation);

            // Act: жмём кнопку "Настроить уведомления"
            var settingsButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Настроить уведомления")).AsButton());
            settingsButton.Click();

            // Вводим значение 5
            var inputBox = GetInputBoxWindow("Настройка уведомлений");
            var textBox = inputBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox();
            textBox.Text = "5";
            ClickOk(inputBox);

            // Проверяем сообщение
            var msgBox = GetMessageBox();
            string msgText = GetMessageBoxText(msgBox);

            Assert.IsTrue(msgText.Contains("5"), $"Ожидалось подтверждение с числом 5, получили: {msgText}");
            ClickOk(msgBox);
        }

        [TestMethod]
        public void TC_TASK_006_CheckAllTasksDisplay_ShouldShowUpcomingAndOverdue()
        {
            var window = app.GetMainWindow(automation);

            // Arrange: добавляем 2 задачи — одну будущую, одну просроченную
            var addTaskButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить задачу")).AsButton());
            addTaskButton.Click();
            var inputBox1 = GetInputBoxWindow("Добавить задачу");
            inputBox1.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Будущая задача";
            ClickOk(inputBox1);
            var dateBox1 = GetInputBoxWindow("Добавить задачу");
            dateBox1.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text =
                DateTime.Now.AddDays(2).ToShortDateString();
            ClickOk(dateBox1);
            ClickOk(GetMessageBox()); // подтверждение "Задача добавлена!"

            addTaskButton.Click();
            var inputBox2 = GetInputBoxWindow("Добавить задачу");
            inputBox2.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Просроченная задача";
            ClickOk(inputBox2);
            var dateBox2 = GetInputBoxWindow("Добавить задачу");
            dateBox2.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text =
                DateTime.Now.AddDays(-2).ToShortDateString();
            ClickOk(dateBox2);
            ClickOk(GetMessageBox()); // подтверждение "Задача добавлена!"

            // Act: проверяем задачи
            var checkTasksButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Проверить задачи")).AsButton());
            checkTasksButton.Click();

            var msgBox = GetMessageBox();
            string msgText = GetMessageBoxText(msgBox);

            // Assert
            Assert.IsTrue(msgText.Contains("Будущая задача"), $"Будущая задача не отображается: {msgText}");
            Assert.IsTrue(msgText.Contains("Просроченная задача"), $"Просроченная задача не отображается: {msgText}");
            ClickOk(msgBox);
        }

        [TestMethod]
        public void TC_TASK_007_ResetData_ShouldClearTasksAndExpenses()
        {
            var window = app.GetMainWindow(automation);

            // 1) Добавим один расход
            var addExpenseButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить расход")).AsButton());
            addExpenseButton.Click();
            var expDesc = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            expDesc.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Тестовый расход";
            ClickOk(expDesc);
            var expAmount = RetryFind(() => GetInputBoxWindow("Добавить расход"));
            expAmount.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "123";
            ClickOk(expAmount);
            ClickOk(GetMessageBox()); // "Расход добавлен"

            // 2) Добавим одну задачу
            var addTaskButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Добавить задачу")).AsButton());
            addTaskButton.Click();
            var taskDesc = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            taskDesc.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text = "Тестовая задача";
            ClickOk(taskDesc);
            var taskDate = RetryFind(() => GetInputBoxWindow("Добавить задачу"));
            taskDate.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox().Text =
                DateTime.Now.AddDays(1).ToShortDateString();
            ClickOk(taskDate);
            ClickOk(GetMessageBox()); // "Задача добавлена!"

            // 3) Нажмём "Сбросить данные" и подтвердим
            var resetButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Сбросить данные")).AsButton());
            resetButton.Click();

            var confirmBox = GetMessageBox();
            ClickYes(confirmBox); // подтверждаем Yes/Да

            var okAfterReset = GetMessageBox(); // "Все данные сброшены."
            string resetMsg = GetMessageBoxText(okAfterReset);
            Assert.IsTrue(resetMsg.Contains("Все данные сброшены"), $"Ожидалось сообщение о сбросе, получили: {resetMsg}");
            ClickOk(okAfterReset);

            // 4) Проверим, что задач нет
            var checkTasksButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Проверить задачи")).AsButton());
            checkTasksButton.Click();

            var noTasksBox = GetMessageBox();
            string noTasksText = GetMessageBoxText(noTasksBox);

            // Сначала закрываем окно, чтобы оно не мешало завершению приложения
            ClickOk(noTasksBox);

            // Принимаем обе формулировки
            bool noTasks =
                noTasksText.Contains("Нет задач") ||
                noTasksText.Contains("Нет добавленных задач");

            Assert.IsTrue(noTasks, $"После сброса задач быть не должно, получили: {noTasksText}");



            // 5) Проверим, что расходы обнулились (Потрачено: 0, Остаток: 50000)
            var detailsButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Показать детали")).AsButton());
            detailsButton.Click();
            var detailsBox = GetMessageBox();
            string detailsText = GetMessageBoxText(detailsBox);
            Assert.IsTrue(detailsText.Contains("Потрачено: 0"), $"После сброса 'Потрачено' должно быть 0. Получили: {detailsText}");
            Assert.IsTrue(detailsText.Contains("Остаток: 50000"), $"После сброса остаток должен быть 50000. Получили: {detailsText}");
            ClickOk(detailsBox);
        }

        [TestMethod]
        public void TC_TASK_008_InvalidNotificationDays_ShouldShowErrorAndKeepOld()
        {
            var window = app.GetMainWindow(automation);

            // 1) Откроем "Настроить уведомления"
            var settingsButton = RetryFind(() => window.FindFirstDescendant(cf => cf.ByName("Настроить уведомления")).AsButton());
            settingsButton.Click();

            // 2) Введём некорректное значение (abc)
            var inputBox = RetryFind(() => GetInputBoxWindow("Настройка уведомлений"));
            var edit = inputBox.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox();
            edit.Text = "abc";
            ClickOk(inputBox);

            // 3) Проверим сообщение об ошибке
            var errBox = GetMessageBox();
            string errText = GetMessageBoxText(errBox);
            Assert.IsTrue(errText.Contains("Введите корректное неотрицательное число"),
                $"Ожидалось сообщение о некорректном значении, получили: {errText}");
            ClickOk(errBox);

            // 4) Убедимся, что значение не изменилось (по умолчанию должно быть 3)
            settingsButton.Click();
            var inputBox2 = RetryFind(() => GetInputBoxWindow("Настройка уведомлений"));
            var edit2 = inputBox2.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).AsTextBox();
            string currentDefault = edit2.Text;
            Assert.AreEqual("3", currentDefault, $"После ошибки значение NotificationDays не должно меняться. Ожидали '3', получили '{currentDefault}'");
            // Закрываем диалог, не меняя
            ClickOk(inputBox2);
        }



        // ===== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ =====

        private Window GetInputBoxWindow(string title)
        {
            return automation.GetDesktop().FindFirstDescendant(cf =>
                cf.ByControlType(FlaUI.Core.Definitions.ControlType.Window)
                  .And(cf.ByName(title))).AsWindow();
        }

        private Window GetMessageBox(int timeoutSec = 5)
        {
            return RetryFind(() =>
            {
                var mainWindow = app.GetMainWindow(automation);
                return mainWindow.ModalWindows.FirstOrDefault();
            }, timeoutSec);
        }

        private Window GetAnyMessageBoxContaining(string expectedText, int timeoutSec = 10)
        {
            return RetryFind(() =>
            {
                // 1) Пробуем найти модальное окно у главного окна
                try
                {
                    var mainWindow = app?.GetMainWindow(automation);
                    var modal = mainWindow?.ModalWindows?.FirstOrDefault();
                    if (modal != null)
                    {
                        var t = modal.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text));
                        if (t != null && (t.Name ?? string.Empty).Contains(expectedText))
                            return modal;
                    }
                }
                catch { /* игнорируем, если окно ещё не готово */ }

                // 2) Фолбэк: сканируем все топ-левел окна рабочего стола
                var desktop = automation.GetDesktop();
                var any = desktop.FindAllChildren(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Window))
                                 .Select(x => x.AsWindow())
                                 .FirstOrDefault(w =>
                                 {
                                     var t = w.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text));
                                     return t != null && (t.Name ?? string.Empty).Contains(expectedText);
                                 });
                return any;
            }, timeoutSec);
        }

        private string GetMessageBoxText(Window msgBox)
        {
            var textElement = msgBox.FindFirstDescendant(cf =>
                cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text));
            return textElement?.Name ?? "";
        }

        private void ClickOk(Window window)
        {
            var okButton = window.FindFirstDescendant(cf =>
                cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button)).AsButton();
            okButton.Invoke();
        }

        private void ClickYes(Window window)
        {
            // Пытаемся найти кнопку "Да" / "Yes"
            var yesBtn = window.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button)
                                                         .And(cf.ByName("Да")))?.AsButton()
                       ?? window.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button)
                                                         .And(cf.ByName("Yes")))?.AsButton();

            if (yesBtn != null)
            {
                yesBtn.Invoke();
                return;
            }

            // Фолбэк: пробуем по AutomationId "6" (стандартный ID для Yes)
            var byId = window.FindFirstDescendant(cf => cf.ByAutomationId("6"))?.AsButton();
            if (byId != null)
            {
                byId.Invoke();
                return;
            }

            // Последний фолбэк — жмём первую кнопку (на случай нестандартной локали)
            var firstBtn = window.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button))?.AsButton();
            if (firstBtn != null)
            {
                firstBtn.Invoke();
                return;
            }

            throw new InvalidOperationException("Не удалось найти кнопку подтверждения (Да/Yes).");
        }

        /// <summary>
        /// Ищет lab_1.exe относительно папки билда тестов, поддерживая Debug/Release и разные TFM.
        /// Если нужно, поменяйте projectName с "lab_1" на имя вашего проекта с приложением.
        /// </summary>
        private string FindAppPath()
        {
            var projectName = "lab_1";
            var baseDir = AppDomain.CurrentDomain.BaseDirectory; // bin\Debug\netX\ (папка тестов)
            var dir = new DirectoryInfo(baseDir);

            // поднимаемся вверх, пока не найдём каталог проекта приложения
            DirectoryInfo solutionRoot = null;
            for (var d = dir; d != null; d = d.Parent)
            {
                if (Directory.Exists(Path.Combine(d.FullName, projectName)))
                {
                    solutionRoot = d;
                    break;
                }
            }
            if (solutionRoot == null)
                throw new DirectoryNotFoundException($"Не удалось найти папку проекта '{projectName}' выше {baseDir}");

            // возможные кандидаты путей (добавьте свои при необходимости)
            var candidates = new[]
            {
                Path.Combine(solutionRoot.FullName, projectName, "bin", "Debug", "lab_1.exe"),
                Path.Combine(solutionRoot.FullName, projectName, "bin", "Release", "lab_1.exe"),
                Path.Combine(solutionRoot.FullName, projectName, "bin", "Debug", "net48", "lab_1.exe"),
                Path.Combine(solutionRoot.FullName, projectName, "bin", "Release", "net48", "lab_1.exe"),
                Path.Combine(solutionRoot.FullName, projectName, "bin", "Debug", "net6.0-windows", "lab_1.exe"),
                Path.Combine(solutionRoot.FullName, projectName, "bin", "Release", "net6.0-windows", "lab_1.exe"),
            };

            foreach (var path in candidates)
            {
                if (File.Exists(path)) return path;
            }

            // Последняя попытка: пробуем найти exe где-нибудь в bin\
            var binDir = Path.Combine(solutionRoot.FullName, projectName, "bin");
            if (Directory.Exists(binDir))
            {
                var exe = Directory.GetFiles(binDir, "lab_1.exe", SearchOption.AllDirectories).FirstOrDefault();
                if (exe != null) return exe;
            }

            throw new FileNotFoundException("Не удалось найти lab_1.exe. Соберите проект приложения (Debug/Release) и повторите.");
        }


        private T RetryFind<T>(Func<T> findFunc, int timeoutSec = 10) where T : class
        {
            var start = DateTime.Now;
            T result = null;
            while ((result = findFunc()) == null)
            {
                if ((DateTime.Now - start).TotalSeconds > timeoutSec)
                    throw new TimeoutException("Не удалось найти элемент вовремя.");
                Thread.Sleep(200);
            }
            return result;
        }
    }
}
