 using Carz_Co.classes.Vehicles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carz_Co.classes
{
    public class VehicleManager
    {
        // Declare variables
        public List<Vehicle> VehicleList { get; set; } = new List<Vehicle>();
        public List<Vehicle> ReservedVehicleList { get; set; } = new List<Vehicle>();
        public Dictionary<Vehicle, List<MaintenanceRecord>> MaintenanceRecords { get; private set; } = new Dictionary<Vehicle, List<MaintenanceRecord>>();

        // Constructor that adds sample data
        public VehicleManager()
        {
            Vehicle[] vehicles =
            [
                new Car("Volvo", "V60", 5, "Gasoline", 160),
                new Car("Ghostbusters-bilen", "1984", 5, "Gasoline", 200),
                new Motorcycle("Harley-Davidson", "Street 750", 2, "Diesel", 120),
                new Truck("Scania", "R500", 3, "Gasoline", 90),
                new Bus("Mercedes", "Citaro",40, "Hybrid", 90),
                new Boat("Yamaha", "242x", 8, "Diesel", 45),
                new Truck("Scoobie-Doo", "R500", 5, "Gasoline", 90)
            ];
            foreach (Vehicle vehicle in vehicles)
            {
                AddVehicle(vehicle);
            }
        }

        // Add method adds the vehicle to VehicleList and also to MaintenanceRecords
        public void AddVehicle(Vehicle vehicle)
        {
            VehicleList.Add(vehicle);
            MaintenanceRecords.TryAdd(vehicle, new List<MaintenanceRecord>());
        }

        // User adds an entry in a vehicle's maintenance record, such as oil change etc...
        public void AddMaintenanceRecord(Vehicle vehicle, string carChange)
        {
            MaintenanceRecord record = new MaintenanceRecord(vehicle, carChange);
            MaintenanceRecords[vehicle].Add(record);
        }
        
        // Method adds car to ReservedVehicles
        public void Reserve(Vehicle vehicle, double price)
        {
            // User sets price of vehicle for what they sold it for
            vehicle.Price = price;
            // Remove vehicle from vehicles
            VehicleList.Remove(vehicle);
            // Add vehicle to reserved vehicles
            ReservedVehicleList.Add(vehicle);
        }

        // Prints all available vehicles
        public void PrintVehicles()
        {
            foreach (var vehicle in VehicleList)
            {
                Console.WriteLine($"{vehicle.Brand} {vehicle.Model} - Fuel: {vehicle.FuelType}, Max Speed: {vehicle.MaxSpeed} km/h");
            }
        }

    }
}
