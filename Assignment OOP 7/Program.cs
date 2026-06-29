using Assignment_OOP_7.cinema;
using System.ComponentModel;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_OOP_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 Question 1

            // Abstraction is the process of exposing only what the user needs and hiding how it is implemented.

            // Encapsulation focuses on how to protect the data by bundling data and methods
            // into a single unit (class) and restricting direct access using access modifiers (private / public).


            // The example is a Coffee Machin
            // Abstraction:-
            // What You Do: You put a mug under the nozzle and press the "Cappuccino" button
            // What You Don't Care About: You don't care about how the machine boils the water
            // to exactly 90°C, how the gears grind the coffee beans,
            // or the pressure used to pump the milk. You just want your coffee!

            // Encapsulation:-
            // What You Are Allowed to Touch(Public): You are only allowed to press
            // the buttons or open the specific lid to add water.

            // What is Locked Away (Private): The boiling water tank,
            // the sharp grinder blades, and the electrical wires are sealed inside the plastic body.
            // You cannot reach in and manually spin the grinder; the machine protects itself(and you) by hiding these parts.


            #endregion

            #region Part 01 Question 2

            // Interface: Can Multiple inheritance needed -  Can not Shared implementation required -
            // Can Represents a capability - Can not Represents an "is-a" hierarchy - Can not Has constructors / fields -
            // Can Loose coupling / extensibility.

            // Abstract Class: Can not Multiple inheritance needed -  Can Shared implementation required -
            // Can not Represents a capabilit - Can Represents an "is-a" hierarchy - Can Has constructors / fields -
            // Can not Loose coupling / extensibility.

            // Abstract: You want to share a common identity and state/variables among closely related classes.
            // You want to provide common, ready - to - use code(concrete methods) that child classes can inherit automatically.

            // Interface: You want to define a specific behavior/capability that can be shared by completely unrelated classes 
            // You need to support multiple inheritance to allow a class to implement multiple distinct behaviors.

            #endregion

            #region Part 01 Question 3

            // a) Can not  write: Appliance a = new Appliance("LG"); 
            // because Appliance is an abstract class, and abstract classes cannot be instantiated (cannot create objects using new so can not use new).



            // b) 1- PowerConsumption(): Abstract Method Because it has not implementation.
            // Every appliance must consume power, but each one calculates it in a completely different way. Making it abstract forces every child class to provide its own specific implementation.

            // 2- Status(): Virtual Method It has a default implementation in the base class, but it can be overridden.
            // Most appliances share a common default state ("Standby"), but some need to change it when active

            // 3- Label(): Concrete Method Because It has a complete, fixed implementation in the base class and is not intended to be overridden.
            // The logic for generating the label string is exactly the same for all appliances.


            // c) It will return "Standby".
            // The Toaster class does not override the Status() method in its code.

            #endregion

            #region Part 01 Question 4

            // Answer (a)
            // A partial class allows you to split a single class definition across multiple files — the compiler merges them into one class
            // Because they want Organize large classes, Team collaboration, Enable code generation and Protect manual code

            // Answer (b)
            // A partial method is declared in one part of a partial class and optionally implemented in another part.
            // Yes, it will still compile perfectly. If a partial method has no implementation, the C# compiler completely removes the method signature and all calls to it during compilation.

            // Answer (c)
            // An extension method lets you add new methods to an existing type without modifying its source code, without inheritance, and without recompiling.
            // The class containing the method must be defined as public static - The extension method itself must be defined as public static - The first parameter of the method must use the this modifier followed by the target type being extended.

            // Answer (d)
            // Log: result = 20
            // $20.00





            #endregion

            #region Part 2

            Cinema cinema = new Cinema("Cinema");
            cinema.OpenCinema();
            
            Console.WriteLine(" // Ticket t = new Ticket(\"Test\", 100);  // ERROR: Cannot create instance of abstract type 'Ticket'");
            Console.WriteLine();

            StandardTicket t1 = new StandardTicket("Inception", 80m, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 100m, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();
            Console.WriteLine();

            Console.WriteLine(" --- Polymorphism: Final Price per Ticket ---");
            Ticket[] tickets = { t1, t2, t3 };
            foreach (Ticket ticket in tickets) 
            {
                Console.WriteLine($"{ticket.GetType().Name} => {ticket.GetFinalPrice():F2}");
            }
            Console.WriteLine();

            Console.WriteLine(" --- Extension Method: Receipt --- ");
            Console.WriteLine(t2.GetReceipt());
            Console.WriteLine();

            Console.WriteLine(" --- Extension Method: Total Revenue --- ");
            Console.WriteLine($" Total Revenue: {tickets.TotalRevenue()}");
            Console.WriteLine();

            cinema.CloseCinema();
            #endregion

        }
    }
}
