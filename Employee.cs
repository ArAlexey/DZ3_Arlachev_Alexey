using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3_Arlachev_Alexey
{
    internal class Employee
    {
        public string Name { get; set; }
        public int Salary { get; set; }
        public Employee (string name, int salary)
        {
            Name = name;
            Salary = salary;
        }
        public virtual double CalculateBonus()
        {
            return 0;
        }
        public virtual void PrintInfo()
        {
            Console.WriteLine($"Сотрудник: {Name}");
            Console.WriteLine($"Зарплата: {Salary}");
            Console.WriteLine($"Бонус: {CalculateBonus()}");
            Console.WriteLine($"Общий доход: {Salary + CalculateBonus()}");
            Console.WriteLine();
        }
    }
}
