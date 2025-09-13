using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ3_Arlachev_Alexey
{
    internal class Vehicle
    {
        public int MaxSpeed { get; set; }
       
        public Vehicle() { }
        public Vehicle(int maxspeed)
        {
            MaxSpeed = maxspeed;
        }
    }
}
