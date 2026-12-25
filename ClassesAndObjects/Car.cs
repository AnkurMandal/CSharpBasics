using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesAndObjects
{
    public class Car
    {
        public string Brand { get; set; }
        public int Speed { get; private set; }
        public static int TotalCars { get; private set; }

        public Car(string brand)
        {
            Brand = brand;
            Speed = 0;
            TotalCars++;
        }

        public void Accelerate(int amount)
        {
            Speed += amount;
        }
    }
}
