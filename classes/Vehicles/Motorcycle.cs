using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carz_Co.classes.Vehicles
{
    internal class Motorcycle : Vehicle, IDriveable
    {

        public Motorcycle(string brand, string model, int passengerCapacity, string fuelType, int maxSpeed)
           : base(brand, model, passengerCapacity, fuelType, maxSpeed)
        {
            Brand = brand;
            Model = model;
            PassengerCapacity = passengerCapacity;
            FuelType = fuelType;
            MaxSpeed = maxSpeed;
        }

        public void Drive()
        {
            Console.WriteLine($"Driving: {Brand} Model: {Model}");
        }

    }
}
