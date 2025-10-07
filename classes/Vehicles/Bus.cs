using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carz_Co.classes.Vehicles
{
    internal class Bus : Vehicle, IDriveable
    {
        public Bus(string brand, string model, int passengerCapacity, string fuelType, int maxSpeed)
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
            Console.Write($"The wheels on the {Brand} {Model} bus go round and round.");
            Thread.Sleep(200); // Teh easter egg
            Console.Write(".");
            Thread.Sleep(200);
            Console.Write(".\n");
        }

    }
}
