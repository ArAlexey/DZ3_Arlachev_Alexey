using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3_Arlachev_Alexey
{
    internal class Developer : Employee
    {
        public double percentBonus = 0.2;
        public Developer(string name, int salary) : base(name, salary) {}
        public override double CalculateBonus()
        {
            return Salary * percentBonus;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"Разработчик: {Name}");
            Console.WriteLine($"Зарплата: {Salary}");
            Console.WriteLine($"Бонус (20% от зарплаты): {CalculateBonus()}");
            Console.WriteLine($"Общий доход: {Salary + CalculateBonus()}");
            Console.WriteLine();
        }
    }
}
