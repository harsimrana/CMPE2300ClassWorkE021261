using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{ 
    // Notice the keyword sealed here
    // It will prevent further inheritance
    internal sealed class ElectricCar: Car, IChargable, INavigable  // class should be the first one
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
            Brand = "Tesala";
            BatteryLevel = 100;
            Console.WriteLine("Electric Car CTRO is called");
        }

        //public new void Start()
        //{
        //    Console.WriteLine("Electric Motor started ");

        //}

        //public override void Start()
        //{
        //    Console.WriteLine("Electric Motor started ");

        //}

        protected override void StartEngine()
        {
            Console.WriteLine("ElectricCar Engine started");
        }

        public void Charge()
        {
            BatteryLevel = 100;
            Console.WriteLine($" {Brand} Battery fully charged");
        }

        public void Navigate(string destination)
        {
            Console.WriteLine($"Navigate to {destination}");
        }
    }
}
