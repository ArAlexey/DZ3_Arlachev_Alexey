using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3_Arlachev_Alexey
{
    internal class Car: Vehicle
    {
        public string Brand { get; set; }
        public Car() { }
        public Car(int maxspeed, string brand) : base (maxspeed)
        {
            Brand = brand;
        }
    }
}
