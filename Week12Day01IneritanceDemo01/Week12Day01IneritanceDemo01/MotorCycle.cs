using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{
    internal class MotorCycle: Vehicle  // Deriving Vehicle 
    {
        public bool HasSideCar { get; set; }

        public override bool NeedsService
        {
            get
            {
                return _distanceTravelled >= 100;
            }
        }

        public MotorCycle()
        {
            Console.WriteLine("MotorCycle CTOR is called");
        }

        public void PopWheelie()
        {
            Console.WriteLine("Motor Cycle performing a wheelie");
        }

        //public new void Start()
        //{
        //    //base.Start();
        //    Console.WriteLine("MotorCycle Engine started");

        //}

        //public override void Start()
        //{
        //    //base.Start();
        //    Console.WriteLine("MotorCycle Engine started");

        //}

        protected override void StartEngine()
        {
            Console.WriteLine("MotorCycle Engine started");
        }
    }
}
