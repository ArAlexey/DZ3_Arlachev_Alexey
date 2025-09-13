using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3_Arlachev_Alexey
{
    internal class Person
    {
        public string Name { get; set; } = "NAME";
        public int Age { get; set; } = 0;
        public Person() { }
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public virtual void Introduce()
        {
            Console.WriteLine($"Имя: {Name}, Возраст: {Age}");
        }


    }
}
