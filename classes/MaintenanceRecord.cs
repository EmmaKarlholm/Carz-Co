using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carz_Co.classes
{
    public class MaintenanceRecord
    {
        public string? Entry { get; set; }
        public Vehicle Vehicle { get; set; }


        public MaintenanceRecord(Vehicle vehicle, string entry)
        {
            Vehicle = vehicle;
            Entry = entry;
        }
    }
}






/*  KEY       VALUE (string)
 * volvo        byt olja
 * saab         byt däck
 * biljävel     List<MaintancerRecord>
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 */