using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab_1;

namespace lab_1
{
    public class Expense    // Модель расхода: что и на какую сумму потратили.
    {
        public string Description { get; set; } // Короткое описание расхода (например, "Отель")
        public decimal Amount { get; set; }     // Сумма расхода

        // Используется в Trip.SaveData() / Trip.LoadData().
        public override string ToString()  // Представление для сохранения в файл: "Описание|Сумма".
        {
            return $"{Description}|{Amount}";
        }
        public static Expense FromString(string line) // Обратная операция: создаём Expense из строки файла.
        {
            var parts = line.Split('|'); // Разделяем по разделителю
            return new Expense(parts[0], decimal.Parse(parts[1])); // parts[0]=описание, parts[1]=сумма
        }
        // Конструктор с обязательными полями.
        public Expense(string description, decimal amount)
        {
            Description = description;
            Amount = amount;
        }
    }

}