using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace G_NET_7_OOP06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions

            #region Q1
            //Q1: What is abstraction in OOP? How is it different from encapsulation?
            //Abstraction in Object - Oriented Programming is the concept of hiding complex implementation details and showing only the essential features of an object.
            //It focuses on what an object does, not how it does it.

            //Encapsulation, on the other hand, is the concept of wrapping data and methods together inside a
            //class and restricting direct access to some of the object's data. This is usually done using access modifiers
            //like private, protected, and public.

            #endregion

            #region Q2

            //Q2: What is the difference between an abstract class and an interface?
            //An abstract class and an interface are both used to achieve abstraction in OOP, but they differ in several ways.
            //
            //First, an abstract class can contain both abstract methods and methods with full implementations.This means it can provide shared functionality for derived classes. An interface, on the other hand, usually contains only method declarations without implementation.
            //
            //Second, an abstract class can have fields, properties, and constructors.An interface cannot have fields or constructors because it only defines a contract that classes must follow.
            //
            //Third, a class in C# can inherit from only one abstract class, because C# does not support multiple inheritance between classes. However, a class can implement multiple interfaces at the same time.
            //
            //Fourth, members inside an abstract class can have different access modifiers such as public, protected, or private. In contrast, members of an interface are public by default.

            //When to use each one
            //should use an abstract class when multiple classes share common behavior or data and you want to provide some base implementation.
            //should use an interface when you want to define a contract that can be implemented by many unrelated classes, especially when you need a class to support multiple behaviors.
            #endregion

            #region Q3
            //a) Can you write:
            //Appliance a = new Appliance("LG");
            //No, this is not allowed.
            //Because Appliance is an abstract class, and abstract classes cannot be instantiated directly.They are meant to be used as base classes for other classes.


            //b) Difference between the three methods

            // 1} PowerConsumption()      public abstract double PowerConsumption();
            //- Abstract method
            //- Has no implementation in the base classMust be implemented in all derived classes
            //- The designer used abstract because every appliance has a different power consumption.

            // 2} Status()         public virtual string Status() => "Standby";
            //- Virtual method
            //- Has a default implementation 
            //- Derived classes can override it if needed

            //3} Label()         public string Label() => $"{Brand} - {PowerConsumption()}W";

            // - Concrete method

            //- Already fully implemented
            //- Derived classes inherit it directly
            //- The designer made it concrete because the same labeling logic works for all appliances.


            //c) If you call Status() on a Toaster object, what will it return? Why ?
            //It will return:  Standby
            //Because the Toaster class does not override Status(), so it uses the default implementation from the base class Appliance.

            #endregion

            #region Q4

            //a) What is a partial class? Why would a developer split Calculator into two files?
            //A partial class allows a class definition to be split across multiple files.All parts are combined by the compiler into one class.
            //Why split it?
            //--> Developers split classes to:
            //-Improve code organization
            //-Separate features(logic vs logging)
            //-Allow multiple developers to work on the same class
            //-Make large classes easier to maintain

            //b) What is a partial method? What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile? Why?
            //A partial method is a method that can be declared in one part of a partial class and optionally implemented in another part.
            // //If the implementation is deleted??
            //Yes, the code will still compile.
            //Because if a partial method has no implementation, the compiler removes both the method declaration and its calls.

            //c) What is an extension method? What are the three rules for writing one?
            //An extension method allows you to add new methods to an existing type without modifying its source code or creating a new derived class.
            /////Three rules for writing an extension method

            //1-It must be inside a static class.
            //2-The method itself must be static.
            //3-The first parameter must use the this keyword and specify the type being extended.


            //d) What will the following code print?  
            //Calculator calc = new Calculator();
            //double result = calc.Add(19.5, 0.5);
            // Console.WriteLine(result.ToCurrency());

            //Print ==>
            //  Log: result = 20
            //$20.00
            #endregion
            #endregion

            #region Part 02 : Practical (Extending the Movie Ticket Booking System)

            Cinema cinema = new Cinema();
            cinema.Open();

            // Ticket t = new Ticket("Test", 100);
            // ERROR: Cannot create instance of abstract type

            Ticket t1 = new StandardTicket("Inception", 80, "A5");
            Ticket t2 = new VIPTicket("Avengers", 200, true, 50);
            Ticket t3 = new IMAXTicket("Dune", 130, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAll();

            Console.WriteLine("\n --- Polymorphism: Final Price per Ticket ---");
            Ticket[] arr = { t1, t2, t3 };

            foreach (var t in arr)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice():F2}");
            }

            Console.WriteLine("\n --- Extension Method: Receipt ---");
            Console.WriteLine(t2.ToReceipt());

            Console.WriteLine("\n --- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {arr.TotalRevenue():F2}");

            cinema.Close();

            #endregion

        }
    }
}
