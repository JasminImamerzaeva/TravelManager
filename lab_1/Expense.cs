using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab_1;

namespace lab_1
{
    public class Expense
    {
        public string Description { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return $"{Description}|{Amount}";
        }
        public static Expense FromString(string line)
        {
            var parts = line.Split('|');
            return new Expense(parts[0], decimal.Parse(parts[1]));
        }

        public Expense(string description, decimal amount)
        {
            Description = description;
            Amount = amount;
        }
    }

}
