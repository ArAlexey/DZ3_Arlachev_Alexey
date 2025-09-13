namespace DZ3_Arlachev_Alexey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person();
            Person person1 = new Student();
            person.Introduce();
            person1.Introduce();
            Car car = new Car();
            car.MaxSpeed = 250;
            car.Brand = "TOYOTA";
            Console.WriteLine($"Максимальня скорость {car.MaxSpeed} km/ч, брэнд {car.Brand}");
            Employee[] employees = new Employee[] { new Manager("Анна", 150000), new Developer("Петр", 120000), new Manager("Ольга", 160000), new Developer("Иван", 130000)};
            Console.WriteLine("Информация о сотрудниках и их бонусах:");
            Console.WriteLine();
            foreach( Employee employee in employees )
            {
                employee.PrintInfo();
            }
            Console.WriteLine("Бонусы сотрудников:");
            foreach (Employee employee in employees)
            {
                double bonus = employee.CalculateBonus();
                Console.WriteLine($"{employee.Name} {bonus}");
            }

        }
    }
}
