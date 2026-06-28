using System.ComponentModel;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;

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

        }
    }
}
