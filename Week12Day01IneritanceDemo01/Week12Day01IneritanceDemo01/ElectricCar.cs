using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{
    internal class ElectricCar: Car
    {
        public int BatteryLevel { get; set; }


        public override bool NeedsService
        {
            get
            {
                if (_distanceTravelled > 20000)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }
        public ElectricCar()
        {
            BatteryLevel = 100;
            Console.WriteLine("Electric Car CTRO is called");
        }

        //public new void Start()
        //{
        //    Console.WriteLine("Electric Motor started ");

        //}

        public override void Start()
        {
            Console.WriteLine("Electric Motor started ");

        }
        public void Charge()
        {
            BatteryLevel = 100;
            Console.WriteLine("Battery fully charged");
        }
    }
}
