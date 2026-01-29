using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1
{
    class Location
    {
        public string PlaceName { get; set; }
        public string Elevation { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string WeatherType { get; set; }
        public Location(string placeName,string elevation, double latitude, double longitutude,string weatherType) 
        {
            this.PlaceName = placeName;
            this.Elevation = elevation;
            this.Latitude = latitude;
            this.Longitude = longitutude;
            this.WeatherType = weatherType;
        }


    }
    internal class Q8
    {
        static void Main(string[] args)
        {
            List<Location> locations = new List<Location>()
            {
                new Location("Delhi", "216 m", 77.1025, 28.7041, "Hot"),
                new Location("Mumbai", "14 m", 72.8777, 19.0760, "Humid"),
                new Location("Shimla", "2206 m", 77.1734, 31.1048, "Cold"),
                new Location("Chennai", "6 m", 80.2707, 13.0827, "Humid"),
                new Location("Bangalore", "920 m", 77.5946, 12.9716, "Moderate")
            };
            Console.WriteLine("Enter Location");
            string? placeName = Console.ReadLine();
            Location? location = locations.FirstOrDefault(l => l.PlaceName == placeName);
            if(location == null)
            {
                Console.WriteLine("Location Not Found");
            }
            else
            {
                Console.WriteLine("Location Found:");
                Console.WriteLine($"Elevation   : {location.Elevation}");
                Console.WriteLine($"Longitude   : {location.Longitude}");
                Console.WriteLine($"Latitude    : {location.Latitude}");
                Console.WriteLine($"WeatherType : {location.WeatherType}");
            }
        }
    }
}
