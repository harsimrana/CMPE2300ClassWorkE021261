using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{
    internal class Vehicle
    {
        public static int TotalVehicles;

        // Good example of protected member only inside the derived class not outside that.
        protected int _distanceTravelled;
        public string Brand { get; set; }

        public int Speed { get; set; }

        // True for properties as well
        public virtual bool NeedsService
        {
            get { if (_distanceTravelled > 10000)
                {
                    return true;
                }
                else {
                    return false;
                }
            }

        }
        // CTOR
        public Vehicle()
        {
            Console.WriteLine("Vehicle CTOR is called");
            TotalVehicles++;
        }

        // Parameterized CTOR
        public Vehicle(string brand, int speed)
        {
            TotalVehicles++;
            Console.WriteLine("Vehicle Parameterized CTOR is called");
            Brand = brand;
            Speed = speed;
        }


        //Static CTOR
        static Vehicle()
        {
            TotalVehicles = 0;
            Console.WriteLine("Vehicle Static CTOR  is called");
        }

        // Make it virtual 
        public virtual void Start()
        {
            Console.WriteLine("Vehicle started");

        }

        public void Stop()
        {
            Console.WriteLine("Vehicle stopped");
        }

    }
}
