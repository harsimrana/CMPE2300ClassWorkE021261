using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week12Day01IneritanceDemo01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Inheritance is an Importance principle of OOP
            // allows one class to derive/acquire the properties and methods of another 
            // class

            // From Vehicle class you can derive Car or Motorcycle or Truck
            // All these vehicles have something common
            // Common features: Brand, model, year, Speed, Start() Stop()
            // Specific features
            //      Car         : number of doors, number of seats
            //      Motorcycle  : has sidecar  Method wheelie()
            //      Truck       : truck bed or cargo Capacity, Load Cargo() 

            // IS - A relation - Car IS A  vehicle

            // We have defined a vehicle class [check Vehicle.cs file]. Now we will derive a class
            // from vehicle - CAR [check Car.cs]


            // Create some objects 

            Car myCar = new Car();

            myCar.Brand = "Toyota";
            //myCar.Speed = 120;
            myCar.NumberOfDoors = 4;

            Console.WriteLine($" Car Information : {myCar.Brand} | {myCar.Speed} | {myCar.NumberOfDoors} ");

            myCar.Start();
            myCar.OpenTrunk();
            myCar.Stop();

            // Add another class MotorCycle [check MotorCycle.cs]

            MotorCycle bike = new MotorCycle();

            bike.Brand = "Yahama";
            bike.Speed = 90;

            bike.Start();
            bike.PopWheelie();
            bike.Stop();

            // Both objects can call Start() Stop() methods inherited from Vehicle class

            // but 
            //myCar.PopWheelie();  // NOT Possible
            //bike.OpenTrunk(); // NOT Possible

            // WHY ??

            // Because PopWheelie belongs only to MotorCycle class 
            // and OpenTruck() belongs only to Car class

            // HOW DO CTOR WORK WITH INHERITANCE
            // 

            // It will call Vehicle CTOR first, why?
            // because when Car object is created, C# must initilize the base class portiong of the 
            // of the object before running the derived class CTOR body.

            // What about parameterized CTOR

            Car brandNewCar = new Car("Nissan", 120, 4);

            Console.WriteLine($" New Car Information : {brandNewCar.Brand} | {brandNewCar.Speed} | {brandNewCar.NumberOfDoors} ");

            // What about STATIC CTOR
            // THE CAR STATIC CTOR will execute before the Vehicle static CTOR in this case
            // This is because C# does not gurantee that the parent class's static CTOR will execute before the child's class
            // Static CTOR
            // But when we create a CAR, the instance CTOR of Vehicle [base class] always executes before the instance CTOR of CAR

            // VERY IMPORTANT POINT
            // Static CTOR are not inherited. Every class maintains its own type initialization.

            //VERY VERY IMPORTANT
            // Can a child class access static members of the parent class???
            // YES, accessible [public, protected] static members are inherited, even though static CTORs themselves are not



            // Week 13 Day 03: 27.11.2026 : Method Hiding using new | Upcasting |  RTTI



            Car myCar1 = new Car();

            myCar.Brand = "Toyota";
            myCar.Speed = 120;
            myCar.NumberOfDoors = 4;

            Console.WriteLine($" Car Information : {myCar.Brand} | {myCar.Speed} | {myCar.NumberOfDoors} ");

            myCar.Start();

            MotorCycle bike1 = new MotorCycle();

            bike1.Start();

            // Upcating:
            /* IS _ A 
             * Car IS - A Vehicle. 
             * Can I store a Car object in a vehicle reference vehicle? 
             */

            Car mycar2 = new Car();

            Vehicle myvehicle2 = mycar2;  // YES

            mycar2.Brand = "Toyota";
            myvehicle2.Brand = "HONDA";

            Console.WriteLine(mycar2.Brand);
            Console.WriteLine(myvehicle2.Brand);
            // Both are references points to the same object

            mycar2.OpenTrunk();     // valid
            myvehicle2.Start();     // Valid 
            myvehicle2.Stop();      // valid
                                    //myvehicle2.OpenTrunk(); // Not VALID  WHY???

            // UPCASTING does not remove any functionaloty from the actual object. It only limits what we can directly access
            // through that reference.

            /* Reference Type vs Actual object type
             * 
             * 
             */
            mycar2.Start();
            myvehicle2.Start();  // IMPORTANT 

            // C# is going to decide method based on the reference type, COMPITE TIME TYPE
            // It is not selecting method based on the actual object type

            Vehicle v1 = new Car();

            Vehicle v2 = new MotorCycle();

            v1.Start();  // valid
            v2.Start();


            // 

            List<Car> cars = new List<Car>();
            List<MotorCycle> bikes = new List<MotorCycle>();

            // I need separate collections
            // eveyone on of these objects IS-A Vehicle, can we maintain just one collection ?? YES
            // 

            List <Vehicle> myvehicles= new List<Vehicle>();  // maintaining all vehicle in one collection

            Car myCar4 = new Car("Totota", 120, 4);

            MotorCycle motorCycle4 = new MotorCycle();
            
            motorCycle4.Brand = "Yamaha";
            motorCycle4.Speed = 90;

            //Vehicle generalVehicle = new Vehicle("Generic", 60);

            // following is possible because of implicit upcasting
            myvehicles.Add(myCar4);
            myvehicles.Add(motorCycle4);
            //myvehicles.Add(generalVehicle);


            foreach (Vehicle v in myvehicles)
            {
                Console.WriteLine($"{v.Brand} | {v.Speed}");
            }

            // PROBLEM
            foreach (Vehicle v in myvehicles)
            {
                v.Start();  // all vehicle started
                            // 
                            // Can we somehow check the actual object type while program is running?
                            // YES - RTTI 
                            // Runtime Type Identification 
                            // It will allow us to test the type of an object during program executing
            }
                Vehicle v5 = new Car();

                // Several methods : GetType() 
                Console.WriteLine(v5.GetType());
                Console.WriteLine(v5.GetType().Name);
                //1.
                if (v5.GetType() == typeof(Car))
                {
                    //v5.OpenTrunk();  // Still not possible   
                }
                //2.
                // using is operator 
                Console.WriteLine(v5 is Car);           // T
                Console.WriteLine(v5 is MotorCycle);    // F
                Console.WriteLine(v5 is Vehicle);       // T   IS-A

                if (v5 is Car)
                {
                    Console.WriteLine("We have a Car Object");
                    //v5.OpenTrunk(); // Still not possible 
                }

                // 3. 
                // using as Operator - WINNER
                // as will try to convert and returns either a compatible reference or NULL

                Car c = v5 as Car;  // Trying to convert v5 reference variable of Vehicle type to Car

                if (c != null)
                {
                    c.Start();
                    c.OpenTrunk();
                }

                Vehicle v6 = new Car();

            // UNCOMMENT to check that

            //MotorCycle m = (MotorCycle) v6;  // IS it going to Work??
            // Will throw an InvalidCastException at  runtime


            // Come back to collection problem

            foreach (Vehicle v in myvehicles)
            {
                if (v is Car c1)
                {
                    c1.Start();
                    c1.OpenTrunk();
                }
                else if (v is MotorCycle m)
                {
                    m.Start();
                    m.PopWheelie();
                }
                else
                {
                    v.Start();
                }
                            
            }

            ElectricCar tesla = new ElectricCar();
            tesla.Brand = "Tesla";
            tesla.Speed = 100;
            tesla.NumberOfDoors = 4;

            tesla.Start();
            tesla.OpenTrunk();
            tesla.Charge();

            // add it into collection

            myvehicles.Add(tesla);


            // print all vehicles again

            foreach (Vehicle v in myvehicles)
            {
                // Whenever dealing with multi level inheritance hierarchy and using if else for 
                // type check , we shoulc check the most specilied derived class FIRST
                // then you should move towards the more general base classes


                if (v is ElectricCar ec)  // Order of condition does matter
                {
                    ec.Start();
                }
                else if (v is Car c1)
                {
                    c1.Start();
                    c1.OpenTrunk();
                }
                
                else if (v is MotorCycle m)
                {
                    m.Start();
                    m.PopWheelie();
                }
                else
                {
                    v.Start();
                }

            }



            // Week 14: Day 01 : Effective way to solve the problem we faced week/ ICA 12
            // virtual and override

            foreach (Vehicle v in myvehicles)
            {
                // Scalable    
                v.Start();
                

            }

            // Week 14 Day 03: Abstract Classes/ Method/ Properties
            // Sealed classes and methods/ properties  
            // NVI - NON - Virtual Interface pattern
            // Will cover following on TUESDAY 
            // Interface
            // Abstract vs Interface


            // Week 15 Day 01 : Interface
            // Like a contract 
            // by implementing contract, a class agrees that it will provide the functionality 
            // but you implement multiple interfaces 

            // IChargable device = new IChargable(); // NOT allowed
            ElectricCar teslcar1 = new ElectricCar();


            IChargable tesla1 = teslcar1;

            //IChargable tesla2 = new ElectricCar();

            //ElectricCar teslaEleCar = tesla2;

            tesla1.Charge(); // It will work fine

            //tesla1.StartEngine(); // Not possible


            IChargable device2 = new MobilePhone();

            device2.Charge();

            // Collection of unrealted objects
            List<IChargable> devices = new List<IChargable>();

            devices.Add(tesla1);
            devices.Add(device2);

            foreach (IChargable device in devices)
            {
                device.Charge();  // NOT going to deal with RTTI 
            }

            //INavigable teslaNavigable = tesla1;
            teslcar1.Navigate("Downtown: Friday dance ");


            // difference between abstract  class and interface 
        }
    }
}
