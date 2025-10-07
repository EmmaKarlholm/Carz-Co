using Carz_Co.classes;
using Carz_Co.classes.Vehicles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using static Carz_Co.VehicleUI;

namespace Carz_Co
{
    public class VehicleUI
    {


        public void ShowMenu()
        {
            string[] menuOptions =
            [
                "Show Vehicles",
                "Add Vehicle",
                "Reserve Vehicle",
                "Show Sales Report",
                "Quit"
            ];

            bool isRunning = true;
            VehicleManager vehicleManager = new VehicleManager();
            SalesAnalyser salesAnalyser = new SalesAnalyser(vehicleManager);

            while (isRunning)
            {
                MenuOptions menu = Menu.ReadOption<string, MenuOptions>("\t\t\tAldor May Cry\n\t\tWhat would you like to do today?", menuOptions);

                switch (menu)
                {
                    //Shows all the current vehicles
                    case MenuOptions.ShowVehicles:
                        Console.Clear();
                        vehicleManager.PrintVehicles();
                        Program.Pause();
                        break;

                        //Adds the vechile after asking for brand, model, passengercapacity, fueltype, maxspeed
                    case MenuOptions.AddVehicle:
                        Console.Clear();
                        string brand = Menu.ReadInput("What brand is the vehicle?",maxLength:40);
                        string model = Menu.ReadInput("What model is the vehicle?", maxLength: 40);
                        int passangerCapacity = Menu.ReadInt("How many passengers does the vehicle hold?", maxInt:50);
                        string fuelType = Menu.ReadInput("What fuel does the vehicle use?", maxLength: 40);
                        int maxSpeed = Menu.ReadInt("What is the vehicle's max speed?", maxInt: 400);
                        Vehicle vehicle = GetVehicleType<Vehicle>(brand, model, passangerCapacity, fuelType, maxSpeed);
                        vehicleManager.AddVehicle(vehicle);
                        break;

                        //Reserves the vehicle and removes it from the vehicle-list
                    case MenuOptions.ReserveVehicle:
                        Console.Clear();
                        List<Vehicle> vehicleList = vehicleManager.VehicleList;
                        // Menu UI for getting index of the car. Uses Linq to put vehicle brand and vehicle model in a string array
                        string[] menuIndexOptions = vehicleList.Select(vehicle => $"{vehicle.Brand} - {vehicle.Model}").ToArray();
                        int reservedVehicleIndex = Menu.ReadOptionIndex<string>("Which vehicle would you like to reserve?", menuIndexOptions);
                        Console.Write("Vehicle Price: ");
                        double price = UserInput.Double();
                        vehicleManager.Reserve(vehicleList[reservedVehicleIndex], price);
                        break;

                        //Shows the budget, the comment color lies, we have been in the red for 2+ years
                    case MenuOptions.ShowSalesReport:
                        salesAnalyser.GenerateSalesReport();
                        Program.Pause();
                        break;

                        //Exit the program
                    case MenuOptions.Quit:
                        Console.WriteLine("\n\n\t\tHave a nice day!");
                        isRunning = false;
                        break;
                }
            }
        }
        // Generic method that returns a type of Vehicle class (eg. Car or Motorcycle). Takes in values to create a new type of vehicle
        private T GetVehicleType<T>(string brand, string model, int passangerCapacity, string fuelType, int maxSpeed) where T : Vehicle
        {
            string[] menuOptions =
            {
                "Car",
                "Motorcycle",
                "Truck",
                "Bus",
                "Boat"
            };
            // Menu UI for choosing type of vehicle
            VehicleTypes menu = Menu.ReadOption<string, VehicleTypes>("What type of vehicle are you adding?", menuOptions);
            switch (menu)
            {
                case VehicleTypes.Car:
                    return (T)(object)new Car(brand, model, passangerCapacity, fuelType, maxSpeed);
                case VehicleTypes.Motorcycle:
                    return (T)(object)new Motorcycle(brand, model, passangerCapacity, fuelType, maxSpeed);
                case VehicleTypes.Truck:
                    return (T)(object)new Truck(brand, model, passangerCapacity, fuelType, maxSpeed);
                case VehicleTypes.Bus:
                    return (T)(object)new Bus(brand, model, passangerCapacity, fuelType, maxSpeed);
                case VehicleTypes.Boat:
                    return (T)(object)new Boat(brand, model, passangerCapacity, fuelType, maxSpeed);
            }
            return default;
        }

        //Options for menu 1
        public enum MenuOptions
        {
            ShowVehicles,
            AddVehicle,
            ReserveVehicle,
            ShowSalesReport,
            Quit
        }

        //Options for choosing vehicletype
        public enum VehicleTypes
        {
            Car,
            Motorcycle,
            Truck,
            Bus,
            Boat
        }
    }
}
