namespace ClassesAndObjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Honda");
            Console.WriteLine(Car.TotalCars);
            Car car2 = new Car("Tata");
            Console.WriteLine(Car.TotalCars);

            car1.Accelerate(40);
            Console.WriteLine(car1.Speed);
            Console.WriteLine(car2.Speed);

            //Object Reference Concept
            Car car3 = car1;
            Console.WriteLine(Car.TotalCars);

            car3.Accelerate(20);
            Console.WriteLine(car3.Speed);
            Console.WriteLine(car1.Speed);
        }
    }
}
