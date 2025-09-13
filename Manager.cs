using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3_Arlachev_Alexey
{
    internal class Manager: Employee
    {
        private const double ManagerBonus = 50000;

        public Manager(string name, int salary) : base(name, salary) {}
        public override double CalculateBonus()
        {
            return ManagerBonus;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"Менеджер: {Name}");
            Console.WriteLine($"Зарплата: {Salary}");
            Console.WriteLine($"Фиксированный бонус: {CalculateBonus()}");
            Console.WriteLine($"Общий доход: {Salary + CalculateBonus()}");
            Console.WriteLine();
        }

    }
}
