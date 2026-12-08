using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{
    // notice the keyword abstract
    internal abstract class Vehicle
    {
        public static int TotalVehicles;

        // Good example of protected member only inside the derived class not outside that.
        protected int _distanceTravelled;
        public string Brand { get; set; }

        public int Speed { get; set; }

        // True for properties as well
        public virtual bool NeedsService
        {
            get
            {
                if (_distanceTravelled > 10000)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }

        //public abstract bool NeedsService { get; set; }

        // CTOR
        public Vehicle()
        {
            Console.WriteLine("Vehicle CTOR is called");
            TotalVehicles++;
        }

        // Parameterized CTOR
        public Vehicle(string brand, int speed = 0)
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
        //public virtual void Start()
        //{

        //    Console.WriteLine(" Performing safety checks");

        //    Console.WriteLine("Vehicle started");

        //    Console.WriteLine("Vehicle is ready");

        //}

        public void Start()  // public non-virtual method 
        {

            Console.WriteLine(" Performing safety checks");
            // Check 
            if (Speed != 0) {
                Console.WriteLine("Cannot Start: Vehicle is already moving");
                return;
            }

            StartEngine();
            //Console.WriteLine("Vehicle started");

            Console.WriteLine("Vehicle is ready");

        }
        // WHY this is protected- because we do not want unrelated classess to call it directly.
        // it abstract because every concrete vehicle must have an implementation of its starting mechanism
        protected abstract void StartEngine();

        //public abstract void Start();
        // There is no body, no curly brakets and the declaration ends with a semicolon
        // An abstract method is implicilty virtual as well, so we do not write both abstract and virtual

        public void Stop()
        {
            Console.WriteLine("Vehicle stopped");
        }

    }
}
