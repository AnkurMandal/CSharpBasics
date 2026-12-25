using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    public class Vehicle
    {
        //public string Brand {  get; set; }

        public string Brand { get;}

        public Vehicle(string brand)
        {
            Brand=brand;
        }


        public void Start()
        {
            Console.WriteLine($"{Brand} is starting");
        }
    }

    public class Car:Vehicle
    {
        public int Doors {  get; set; }

        public Car(string brand, int doors) : base(brand)
        {
            Doors=doors;
        }
    }

    public class Bike:Vehicle
    {
        public bool HasCarrier {  get; set; }

        public Bike(string brand,bool hasCarrier):base(brand)
        {
            HasCarrier=hasCarrier;
        }
    }
}
