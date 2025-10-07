using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carz_Co.classes
{
    public abstract class Vehicle
    {
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int PassengerCapacity { get; set; }
        public string? FuelType { get; set; }
        public int MaxSpeed { get; set; }
        public double Price { get; set; } = 0;

        public Vehicle(string brand, string model, int passengerCapacity, string fuelType, int maxSpeed)
        {
            Brand = brand;
            Model = model;
            PassengerCapacity = passengerCapacity;
            FuelType = fuelType;
            MaxSpeed = maxSpeed;
        }

    }

   
}
