using Carz_Co.classes.Vehicles;
using Carz_Co.classes;
using Carz_Co;

namespace Carz_Co
{
    internal class Program
    {
        static void Main(string[] args)
        {



            //Console.WriteLine("Alla fordon:");
            ////PrintVehicles(vehicles);

            //Console.WriteLine("\nFordon som går på Gasoline och har en maxhastighet över 150 km/h:");
            ////var filteredVehicles = FilterVehicles(vehicles, vehicle => vehicle.FuelType == "Gasoline" && vehicle.MaxSpeed > 150);
            ////PrintVehicles(filteredVehicles);

            //Console.WriteLine("\nFordon sorterade efter maxhastighet (fallande):");
            ////var sortedVehicles = vehicles.OrderByDescending(v => v.MaxSpeed).ToList();
            ////PrintVehicles(sortedVehicles);

            //Console.ReadKey();

            var menu = new VehicleUI();
            menu.ShowMenu();
        }

        static List<Vehicle> FilterVehicles(List<Vehicle> vehicles, Func<Vehicle, bool> criteria)
        {
            return vehicles.Where(criteria).ToList();
        }

        static void SellVehicle(List<Vehicle> vehicles, Vehicle vehicle)
        {
            Console.WriteLine($"\nSäljer fordon: {vehicle}");
            vehicles.Remove(vehicle);
        }


        public static void Pause()
        {
            Console.WriteLine("\nPlease press any key . . .");
            Console.ReadKey();
        }
        //static void DriveVehicles(List<Vehicle> vehicles)
        //{
        //    foreach (var vehicle in vehicles)
        //    {
        //        vehicle.Drive();
               
        //    }
        //}

    }
}
