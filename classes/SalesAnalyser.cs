using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carz_Co.classes
{
    public class SalesAnalyser
    {
        VehicleManager? _vehicleManager;

        public SalesAnalyser(VehicleManager vehicleManager)
        {
            _vehicleManager = vehicleManager;
        }

        public void GenerateSalesReport()
        {
            double totalIncome = 0;
            Console.WriteLine($"Vehicle\tSold for");
            
            // Go through all vehicles, their individual prices and add them together
            foreach (Vehicle vehicle in _vehicleManager.ReservedVehicleList)
            {
                Console.WriteLine($"{vehicle.Brand} - {vehicle.Model}\t{vehicle.Price} kr");
                totalIncome = totalIncome + vehicle.Price;
            }
            Console.WriteLine($"Total Sales revenue: {totalIncome}");
        }
    }
}
