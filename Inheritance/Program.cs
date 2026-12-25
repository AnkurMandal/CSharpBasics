namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Car car = new Car { Brand = "Honda", Doors = 4 };
            //car.Start(); // Honda is starting  (Start comes from Vehicle)

            //Bike bike = new Bike {Brand = "Hero", HasCarrier=true };
            //bike.Start();

            Car car = new Car("honda",4);
            car.Start();

            Bike bike = new Bike("hero",false);
            bike.Start();

            Vehicle v = new Car("Kia", 4);
            v.Start();

            //Console.WriteLine(v.Doors);// compile error CS1061: Vehicle has no Doors
            Console.WriteLine(car.Doors);
        }
    }
}
