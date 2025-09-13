using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3_Arlachev_Alexey
{
    internal class Student: Person
    {
        public int Grade { get; set; }
        public Student () {}
        public Student (string name, int age, int grade): base (name, age)
        {
            Grade = grade;
        }
        public override void Introduce()
        {
            base.Introduce();
            Console.WriteLine($"Оценка: {Grade}");
        }
    }
}
