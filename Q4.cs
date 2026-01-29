using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Assignment1
{
    internal class Q4
    {
        static void Deserialize(List<Car> cars)
        {
            string json = JsonSerializer.Serialize(cars);
            string fileName = "cars.json";
            File.WriteAllText(fileName, json);
        }
        static void Serialize()
        {
            string json = File.ReadAllText("cars.json");
            List<Car>? cars = JsonSerializer.Deserialize<List<Car>>(json);
            foreach(Car car in cars)
            {
                Console.WriteLine($"Car make {car.make} mode {car.model} year {car.year} price {car.price}");
            }

        }
        static void Main(string[] args)
        {
            List<Car> cars = new List<Car>();
            for(int i = 0;i<5;i++)
            {
                Console.WriteLine("Enter Car make");
                string? make = Console.ReadLine();
                Console.WriteLine("Enter Car model");
                string? model = Console.ReadLine();
                Console.WriteLine("Enter year");
                int year = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter price");
                int price = Convert.ToInt32(Console.ReadLine());
                cars.Add(new Car(make, model, year, price));
            }
            Deserialize(cars);
            Serialize();
        }
    }
}
