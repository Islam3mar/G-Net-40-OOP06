using System.Collections;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Dynamic;
using System.Numerics;
using System.Reflection.Metadata;
using System.Security.Principal;
using System.Threading.Channels;
using G_Net_40_OOP06.Classes;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_Net_40_OOP06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            // Part 01 : Theoretical Questions

            // Q1 : What is abstraction in OOP? How is it different from encapsulation?
            // Give a real-world example (not from the session) that shows the difference between the two

            // Abstraction
            // Abstraction is the process of exposing only what an object does, while hiding how it does it.
            // It focuses on the design level — defining a simple contract(interface or abstract class)
            // that the caller depends on, without knowing the internal implementation details.
            // It answers the question "What can this object do?"


            // Encapsulation
            // Encapsulation is about protecting an object's internal state.
            // It focuses on the implementation level — bundling data (fields) with the methods that operate on it,
            // and controlling access to that data using access modifiers (private, protected)
            // and properties, so the internal representation can't be changed or accessed directly from outside the class.


            // real - world example(not from the session) that shows the difference between the two

            // ===== Abstraction: simple interface — WHAT the user can do =====

            //          public interface ICoffeeMachine
            //          {
            //              void MakeEspresso();
            //              void MakeLatte();
            //          }

            //          public class CoffeeMachine : ICoffeeMachine
            //          {
            //              // ===== Encapsulation: internal state is private — HOW it's protected =====

            //              private int waterLevel = 100;     // can't be accessed directly from outside
            //              private double temperature = 90;  // can't be accessed directly from outside
            //              private double pressure = 15;

            //              // The only way to "see" the water level indirectly
            //              public bool IsWaterLow() => waterLevel < 20;

            //              public void MakeEspresso()
            //              {
            //                  HeatWater();
            //                  BuildPressure();
            //                  Console.WriteLine("Espresso ready ");
            //                  waterLevel -= 10;
            //              }

            //              public void MakeLatte()
            //              {
            //                  HeatWater();
            //                  BuildPressure();
            //                  Console.WriteLine("Latte ready ");
            //                  waterLevel -= 15;
            //              }

            //              // Private = hidden from outside, protected by encapsulation
            //              private void HeatWater() => temperature = 92;
            //              private void BuildPressure() => pressure = 15;
            //          }


            //// The user only sees the simple contract (Abstraction)

            // ICoffeeMachine machine = new CoffeeMachine();
            // machine.MakeEspresso();   //  user calls this
            // machine.MakeLatte();      //  user calls this

            //// machine.HeatWater();      compile error — private, not accessible
            //// machine.temperature = 200;   compile error — private, not accessible

            //---------------------------------------------------------------------------------------------


            // Q2: What is the difference between an abstract class and an interface?
            // Give at least four differences.
            // When would you choose one over the other?


            // Interface:
            // Multiple inheritance =>  A class can implement multiple interfaces
            // Shared implementation => Cannot provide implemented (concrete) members (aside from C# 8+ default methods,
            //                          which are the exception, not the rule)
            // What it represents =>    Represents a capability — "what you can do" (e.g., IPrintable, IComparable)
            // Constructors / fields => Cannot have constructors or instance fields
            // Members must be implemented => Every member must be implemented by the implementing class


            // Abstract Class:
            // Multiple inheritance =>  A class can inherit only one abstract class
            // Shared implementation => Can provide fully implemented members shared by all children
            // What it represents =>    Represents an identity — "what you are" (e.g., Payment, Shape, Vehicle)
            // Constructors / fields => Can have constructors, fields, and constructor logic
            // Members must be implemented => Only abstract members must be overridden;
            //                                virtual/concrete members are optional to override



            //  When to Choose Which:
            //	Choose an interface when you're describing a capability that unrelated classes might share (e.g., a Car and a Duck can both be IMovable), or when a class needs to support more than one contract at once.
            //	Choose an abstract class when there is shared implementation/state that all derived classes should reuse(avoiding code duplication), and the classes share a true "is-a" relationship — a common identity and constructor logic.


            //------------------------------------------------------------------------------------------------


            // Q3 : Look at the following code and answer the questions below:

            //        public abstract class Appliance
            //        {
            //            public string Brand { get; set; }

            //            protected Appliance(string brand) { Brand = brand; }

            //            public abstract double PowerConsumption();

            //            public virtual string Status() => "Standby";

            //            public string Label() => $"{Brand} - {PowerConsumption()}W";
            //        }

            //        public class WashingMachine : Appliance
            //        {
            //            public WashingMachine(string brand) : base(brand) { }
            //            public override double PowerConsumption() => 500;
            //            public override string Status() => "Washing";
            //        }

            //        public class Toaster : Appliance
            //        {
            //            public Toaster(string brand) : base(brand) { }
            //            public override double PowerConsumption() => 800;
            //        }

            // a) Can you write: Appliance a = new Appliance("LG"); ? Why or why not?
            // b) What is the difference between the three methods: PowerConsumption(),
            // Status(), and Label()? Why did the designer make each one abstract, virtual, or concrete?
            // c) If you call Status() on a Toaster object, what will it return? Why?



            // a) Can you write: Appliance a = new Appliance("LG");  ?
            // Answer:
            // No, this will not compile.Appliance is declared abstract,
            // and an abstract class can never be instantiated directly — even though it has a constructor(used only by derived classes via base(...)) and even though not all of its members are abstract.
            // The compiler blocks 'new Appliance(...)' with an error such as "Cannot create an instance of the abstract class or interface 'Appliance'". You can only create instances of concrete derived classes such as WashingMachine or Toaster.



            // b) Difference between PowerConsumption(), Status(), and Label()
            // Member               -    Kind                   -    Why the designer chose this?
            // PowerConsumption()   -    abstract               -    Every appliance MUST calculate its own power usage differently — there is no sensible default, so it's forced (abstract) so every child is required to implement it.
            // Status()             -    virtual                -    Most appliances share a reasonable default ("Standby"), but some (like WashingMachine) need to override it with a more specific state. virtual gives a default while still allowing overriding.
            // Label()              -    concrete (non-virtual) -    The formatting logic (Brand + PowerConsumption() + "W") is exactly the same for every appliance — there's no reason any child would need to change it, so it's fully implemented once in the base class and simply reused (inherited) by all children.




            // c) What does calling Status() on a Toaster object return?
            // Answer :
            // It returns "Standby".Toaster does not override the Status() method,
            // so it uses the base class's virtual implementation of Status(),
            // which always returns "Standby". (This is different from WashingMachine,
            // which does override Status() to return "Washing".)





            //-----------------------------------------------------------------------------------------------------

            // Q4 : Look at the following code and answer the questions below:

            //     // File: Calculator.cs
            //        public partial class Calculator
            //        {
            //            public double LastResult { get; private set; }
            //            partial void OnCalculated(double result);

            //            public double Add(double a, double b)
            //            {
            //                LastResult = a + b;
            //                OnCalculated(LastResult);
            //                return LastResult;
            //            }
            //        }

            //        // File: Calculator.Logging.cs
            //        public partial class Calculator
            //        {
            //            partial void OnCalculated(double result)
            //            {
            //                Console.WriteLine($"Log: result = {result}");
            //            }
            //        }

            //        // File: DoubleExtensions.cs
            //        public static class DoubleExtensions
            //        {
            //            public static string ToCurrency(this double value)
            //                => $"${value:F2}";
            //        }


            // a) What is a partial class? Why would a developer split Calculator into two files?
            // b) What is a partial method? What happens if the OnCalculated()
            // implementation in Calculator.Logging.cs is deleted — will the code still compile? Why?
            // c) What is an extension method? What are the three rules for writing one?
            // d) What will the following code print?


            //Calculator calc = new Calculator();
            //double result = calc.Add(19.5, 0.5);
            //Console.WriteLine(result.ToCurrency());





            // a) What is a partial class? Why split Calculator into two files?
            // Answer:
            // A partial class lets a single class definition be spread across multiple files;
            // the compiler merges all the parts into one class at compile time
            // (at runtime there is no such thing as "partial" — it behaves as one normal class).
            // Splitting Calculator into Calculator.cs and Calculator.Logging.cs keeps the core arithmetic logic separate from the logging/auxiliary behavior,
            // so the class stays organized, is easier for a team to work on in parallel, and the main logic file doesn't get cluttered with logging concerns.




            //  b) What is a partial method? What happens if OnCalculated() in Calculator.Logging.cs is deleted?
            //  Answer:
            //  A partial method is declared(signature only) in one part of a partial class,
            //  with its implementation optionally provided in another part.If no part implements it,
            //  the method — and every call to it — is silently removed by the compiler at compile time;
            //  there is zero runtime overhead and no error.
            //  So if the implementation in Calculator.Logging.cs is deleted,
            //  the code will still compile perfectly fine: the OnCalculated(LastResult)
            //  call inside Add() is simply erased, and Add() keeps working, it just no longer logs anything.




            // c) What is an extension method? What are the three rules for writing one?
            // Answer:
            // An extension method lets you add a new method to an existing type without modifying its source code,
            // without inheritance, and without recompiling the original type.It looks like an instance method when called,
            // but the compiler actually translates the call into a normal static method call.

            // The three rules:
            // 1) It must be defined inside a static class.
            // 2) The method itself must be static.
            // 3) The first parameter must be marked with the 'this' keyword,
            //    followed by the type being extended(this is what makes the type appear to "gain" the method).




            // d) What will the following code print?

            // Calculator calc = new Calculator();
            // double result = calc.Add(19.5, 0.5);
            // Console.WriteLine(result.ToCurrency());

            // Answer:
            // First, Add(19.5, 0.5) sets LastResult = 20 and calls OnCalculated(20), which prints:
            // Log: result = 20

            // Then result (20) is formatted using the ToCurrency() extension method as F2 (two decimal places) with a $ sign,
            // so the final Console.WriteLine prints:
            // $20.00

            // So the full console output, in order, is:
            // Log: result = 20
            // $20.00



            #endregion



            #region Part 02

            //// Part 02 : Practical (Extending the Movie Ticket Booking System)

            //Projector projector = new Projector();
            //Cinema cinema1 = new Cinema("Cinema 1", projector);

            //cinema1.OpenCinema();

            //// a. Plain Ticket cannot be created — compiler prevents it
            //// Ticket t = new Ticket("Test", 100);  // ERROR: Cannot create an instance of the abstract class 'Ticket'

            //// b. Create one of each ticket type + book all
            //StandardTicket ticket1 = new StandardTicket("Inception", 80, "A5");
            //VIPTicket ticket2 = new VIPTicket("Avengers", 200, true);
            //IMAXTicket ticket3 = new IMAXTicket("Dune", 130, true);

            //ticket1.Book();
            //ticket2.Book();
            //ticket3.Book();

            //// c. Add to cinema and print through Cinema.Reporting
            //cinema1.AddTicket(ticket1);
            //cinema1.AddTicket(ticket2);
            //cinema1.AddTicket(ticket3);

            //Console.WriteLine();
            //cinema1.PrintAllTickets();

            //// d. Polymorphism: loop through Ticket[] and call abstract method
            //Ticket[] tickets = { ticket1, ticket2, ticket3 };

            //Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
            //foreach (Ticket t in tickets)
            //{
            //    Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice():F2}");
            //}

            //// e. Extension method: receipt
            //Console.WriteLine("\n--- Extension Method: Receipt ---");
            //Console.WriteLine(ticket2.GenerateReceipt());

            //// f. Extension method: total revenue
            //Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            //Console.WriteLine($"Total Revenue: {tickets.GetTotalRevenue():F2}");

            //// g. Close cinema
            //cinema1.CloseCinema();

            #endregion
        }
    }
}
