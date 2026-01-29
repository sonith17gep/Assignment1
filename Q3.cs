using System;
using System.Collections.Generic;

namespace Assignment1
{
    class Car
    {
        public string? make { get; set; }
        public string? model { get; set; }   // Primary Key
        public int year { get; set; }
        public int price { get; set; }

        public Car(string? make, string? model, int year, int price)
        {
            this.make = make;
            this.model = model;
            this.year = year;
            this.price = price;
        }

        public void Display()
        {
            Console.WriteLine($"Make: {make}, Model: {model}, Year: {year}, Price: {price}");
        }
    }

    class CarCatalog
    {
        private List<Car> carCatalog;

        public CarCatalog()
        {
            carCatalog = new List<Car>();
        }

        public void AddCar(Car car)
        {
            if (SearchCar(car.model) != null)
            {
                Console.WriteLine("Car with this model already exists.");
                return;
            }

            carCatalog.Add(car);
            Console.WriteLine("Car added successfully.");
        }

        public bool UpdateCar(string model, string make, int year, int price)
        {
            Car car = SearchCar(model);
            if (car == null)
                return false;

            car.make = make;
            car.year = year;
            car.price = price;
            return true;
        }

        public Car SearchCar(string model)
        {
            return carCatalog.Find(c => c.model == model);
        }

        public void ListCars()
        {
            if (carCatalog.Count == 0)
            {
                Console.WriteLine("Catalog is empty.");
                return;
            }

            foreach (Car car in carCatalog)
            {
                car.Display();
            }
        }

        // Delete Car
        public bool DeleteCar(string model)
        {
            Car car = SearchCar(model);
            if (car == null)
                return false;

            carCatalog.Remove(car);
            return true;
        }
    }

    internal class Q3
    {
        static void Main(string[] args)
        {
            CarCatalog catalog = new CarCatalog();
            int choice;

            do
            {
                Console.WriteLine("\n--- Car Catalog Menu ---");
                Console.WriteLine("1. Add Car");
                Console.WriteLine("2. Modify Car");
                Console.WriteLine("3. Search Car");
                Console.WriteLine("4. List All Cars");
                Console.WriteLine("5. Delete Car");
                Console.WriteLine("6. Quit");
                Console.Write("Enter choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Make: ");
                        string? make = Console.ReadLine();
                        Console.Write("Enter Model: ");
                        string? model = Console.ReadLine();
                        Console.Write("Enter Year: ");
                        int year = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Price: ");
                        int price = Convert.ToInt32(Console.ReadLine());
                        catalog.AddCar(new Car(make, model, year, price));
                        break;

                    case 2:
                        Console.Write("Enter Model to Update: ");
                        model = Console.ReadLine();
                        Console.Write("Enter New Make: ");
                        make = Console.ReadLine();
                        Console.Write("Enter New Year: ");
                        year = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter New Price: ");
                        price = Convert.ToInt32(Console.ReadLine());
                        if (catalog.UpdateCar(model, make, year, price))
                            Console.WriteLine("Car updated successfully.");
                        else
                            Console.WriteLine("Car not found.");
                        break;

                    case 3:
                        Console.Write("Enter Model to Search: ");
                        model = Console.ReadLine();
                        Car car = catalog.SearchCar(model);
                        if (car != null)
                            car.Display();
                        else
                            Console.WriteLine("Car not found.");
                        break;

                    case 4:
                        catalog.ListCars();
                        break;

                    case 5:
                        Console.Write("Enter Model to Delete: ");
                        model = Console.ReadLine();
                        if (catalog.DeleteCar(model))
                            Console.WriteLine("Car deleted successfully.");
                        else
                            Console.WriteLine("Car not found.");
                        break;

                    case 6:
                        Console.WriteLine("Exiting application...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 6);
        }
    }
}
