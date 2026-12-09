using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{
    internal class MobilePhone:IChargable
    {
        public string Brand { get; set; }

        public int BatteryLevel { get; private set; }
        public MobilePhone()
        {
            Brand = "Samsung";
            BatteryLevel = 50;
        }

        public void Charge()
        {
            BatteryLevel = 100;
            Console.WriteLine($" {Brand} phone is fully charged");
        }
    }
}
