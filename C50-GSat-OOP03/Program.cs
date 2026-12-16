using System.Diagnostics.Contracts;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP03
{

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //a-Abstraction is the process of hiding complex internal
            //implementation details and exposing only the essential features
            //and behaviors relevant to the user or other parts of a program.
            //-----------------------------------------------------------------------------------------------
            // b- Reduces complexity: Lets developers focus on what an object does rather than how it does it.
            //  Isolates changes(Decoupling): Internal logic can be updated or refactored without breaking code that relies on the exposed interface.
            //Improves maintainability and reusability: Makes components cleaner, easier to reason about, and reusable across features or projects.
            // Defines clear contracts: Enforces consistent expectations for what subclasses or implementations must provide.
            #endregion
            #region Question 2
            //a-An Abstract Class
            //is a shared base for related classes that can hold state, constructors, and partial implementation, while an Interface is a behavior contract
            //(what a class can do) with no constructors or object state, implementable by unrelated classes.
            //-----------------------------------------------------------------------------------------------
            //b-You want to apply the same capability across unrelated classes or across different inheritance hierarchies
            //(for example, both Bird and Airplane implementing IFlyable).
            //A class needs to fulfill multiple independent contracts or behaviors at once.
            //Your primary goal is specifying what a class can do, rather than sharing core base state or class hierarchy.
            //-----------------------------------------------------------------------------------------------
           //c- Multiple abstract classes: No, in standard single-inheritance OOP.
           //Multiple interfaces: Yes, a class can implement multiple interfaces.
            #endregion
        }
    }
}
