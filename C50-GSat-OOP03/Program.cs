using System.Diagnostics.Contracts;
using System.Numerics;
using System.Threading.Channels;
using System.Timers;
using System.Xml.Linq;
using static C50_GSat_OOP03.DeliveryAddress;
using static C50_GSat_OOP03.DeliveryAddress.Shipment;
using static C50_GSat_OOP03.DeliveryAddress.Shipment.DeliveryCenter;
using static C50_GSat_OOP03.DeliveryAddress.Shipment.ExpressShipment;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP03
{


    #region shipment
    public struct DeliveryAddress
    {
        public string City = null!;
        public string Street = null!;
        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
        }
        public override string ToString()
        {
            return Street + ", " + City;
        }
        public class Shipment
        {
            private string trackingCode = null!;
            private string description = null!;
            private decimal weight;
            private decimal deliveryFee;
            public string TrackingCode
            {
                get { return trackingCode; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Tracking code cant be empty");
                    trackingCode = value;
                }
            }
            public string Description
            {
                get { return description; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Description cant be empty");
                    description = value;
                }
            }
            public decimal Weight
            {
                get { return weight; }
                set
                {
                    if (value <= 0)
                        Console.WriteLine("Weight must be more than 0");
                    weight = value;
                }
            }
            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                set
                {
                    if (value < 0)
                        Console.WriteLine("Delivery fee cant be negative");
                    deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }



            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }
            public virtual decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public virtual void printShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} kg");
                Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
                Console.WriteLine($"Destination: {Destination}");
                Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
            }


            public void updateWeight(int updateWeight)
            {
                weight = updateWeight;
            }
            public void updateWeight(int updateWeight, int packingWeight)
            {
                weight = updateWeight + packingWeight;
            }
            public class standardShipment : Shipment
            {
                public standardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                    : base(trackingCode, description, weight, deliveryFee, destination)
                {

                }
                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5); }
                }
                public override void printShipment()
                {
                    base.printShipment();
                    Console.WriteLine($"trackingCode: {TrackingCode}description: {description} weight:{weight}EstimatedCost:{EstimatedCost} ");
                }
            }
            public class ExpressShipment : Shipment
            {
                public decimal expressFee;
                public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                    : base(trackingCode, description, weight, deliveryFee, destination)
                {

                }
                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5) + expressFee; }
                }
                public override void printShipment()
                {
                    base.printShipment();
                    Console.WriteLine($"trackingCode: {TrackingCode}description: {description} weight:{weight}deliveryFee:{deliveryFee}expressFee:{expressFee} ");
                }
                public class InternationalShipment : Shipment
                {
                    public decimal CustomsFee;
                    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                        : base(trackingCode, description, weight, deliveryFee, destination)
                    {

                    }
                    public override decimal EstimatedCost
                    {
                        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
                    }
                    public override void printShipment()
                    {
                        base.printShipment();
                        Console.WriteLine($"trackingCode: {TrackingCode}description: {description} weight:{weight}deliveryFee:{deliveryFee}CustomsFee:{CustomsFee} ");
                    }
                    public virtual string GenerateCustomsReport()
                    {
                        return "International Customs Report";
                    }
                    public class PriorityInternationalShipment : InternationalShipment
                    {
                        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
                        {
                        }

                        public sealed override string GenerateCustomsReport()
                        {
                            return "Priority International Customs Report";
                        }
                    }
                }
                public class Driver
                {
                    public int driverId { get; set; }
                    public string name { get; set; } = null!;
                    public int phoneNumber { get; set; }
                    public Driver(int driverId, string name, int phoneNumber)
                    {
                        this.driverId = driverId;
                        this.name = name;
                        this.phoneNumber = phoneNumber;
                    }

                }

            }
            public class DeliveryCenter
            {
                private Shipment[] shipments;
                private int count;

                public string CenterName { get; set; }

                public Driver CenterDriver { get; set; }
                public DeliveryCenter(string centerName, Driver driver)
                {
                    CenterName = centerName;
                    CenterDriver = driver;
                    shipments = new Shipment[20];
                    count = 0;
                }
                public Shipment this[int index]
                {
                    get
                    {
                        if (index >= 0 && index < count)
                            return shipments[index];

                        return null;
                    }
                    set
                    {
                        if (index >= 0 && index < count)
                            shipments[index] = value;
                    }
                }
                public Shipment this[string trackingCode]
                {
                    get
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (shipments[i].TrackingCode == trackingCode)
                                return shipments[i];
                        }

                        return null;
                    }
                }
                public bool AddShipment(Shipment shipment)
                {
                    if (shipment == null || count >= 20)
                        return false;

                    shipments[count] = shipment;
                    count++;
                    return true;
                }
                public bool RemoveShipment(string trackingCode)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                            for (int j = i; j < count - 1; j++)
                                shipments[j] = shipments[j + 1];

                            shipments[count - 1] = null;
                            count--;
                            return true;
                        }
                    }

                    return false;
                }
                public void PrintAllShipments()
                {
                    Console.WriteLine($"\n--- All Shipments in {CenterName} ---");

                    if (count == 0)
                    {
                        Console.WriteLine("No shipments found.");
                        return;
                    }

                    for (int i = 0; i < count; i++)
                        shipments[i].printShipment();
                }
                public static class DeliveryHelper
                {
                    public static void PrintShipmentDetails(Shipment shipment)
                    {
                        shipment.printShipment();
                    }
                }
                public sealed class CompletedShipment : Shipment
                {
                    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
                    {
                    }
                }
    #endregion


            }


        }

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
                #region main
                Driver DRIVER = new Driver(20, "ahmed", 0111111);

                DeliveryCenter CENTER = new DeliveryCenter("Cairo Center", DRIVER);
                DeliveryAddress address = new DeliveryAddress("Cairo", "Shoubra");
                standardShipment standardShipment = new standardShipment("aav1", "shuobra", 22.22m, 50.5m, address);
                ExpressShipment ExpressShipment = new ExpressShipment("aav1", "shuobra", 22.22m, 50.5m, address);
                InternationalShipment InternationalShipment = new InternationalShipment("aav1", "shuobra", 1.22m, 50.5m, address);

                CENTER.AddShipment(standardShipment);
                CENTER.AddShipment(ExpressShipment);
                CENTER.AddShipment(InternationalShipment);
                CENTER.PrintAllShipments();
                DeliveryHelper.PrintShipmentDetails(standardShipment);
                DeliveryHelper.PrintShipmentDetails(ExpressShipment);
                DeliveryHelper.PrintShipmentDetails(InternationalShipment);
                standardShipment.updateWeight(12);
                standardShipment.updateWeight(12, 15);
                Shipment[] shipments =
                {
                       standardShipment,
                       ExpressShipment,
                   InternationalShipment
                };


                foreach (Shipment shipment in shipments)
                {
                    shipment.printShipment();
                }
                // CompletedShipment is sealed, so no class can inherit from it.

                // GenerateCustomsReport is sealed, so derived classes cannot override it again.
                #endregion




            }
        }
             
    
}   }
