using System.Diagnostics.Contracts;
using System.Numerics;
using System.Threading.Channels;
using System.Timers;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP03
{


    internal class Program
    {
        
        static void Main(string[] args)
        {
            #region Question 1
            //a-Method Overloading: Defining multiple methods with the same name in the same class using different parameters(compile-time polymorphism).
            //Method Overriding: Redefining an inherited method in a derived class with the same signature to change its behavior(runtime polymorphism).
            //----------------------------------------------------------------------------------------------
            //Static Binding: Resolving which method to call at compile time(e.g., overloaded or non-virtual methods).
            //Dynamic Binding: Resolving which method to call at runtime based on the actual object type(e.g., overridden virtual/abstract methods).
            #endregion
            #region Question2
            //a) What is the purpose of the sealed keyword when applied to a class?
            // Prevents any other class from inheriting from it.
            //----------------------------------------------------------------------------------------------
            //b)Sealed method: An overridden method in a derived class that cannot be overridden further by subclasses deeper in the hierarchy.
            //----------------------------------------------------------------------------------------------
            // c)No, because sealing the method explicitly stops further overriding in derived classes to preserve its behavior and / or allow compiler optimizations.
            #endregion

        }
    }
}
