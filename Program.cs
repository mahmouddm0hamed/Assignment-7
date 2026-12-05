
#region Part01

#region Q1
// a) What is the difference between Method Overloading and Method Overriding?
// Method Overloading means defining several methods with the same name but different
// parameters (different number or types) in the same class. The compiler chooses which
// one to call based on the arguments.
// Example: UpdateWeight(decimal w) and UpdateWeight(decimal w, decimal packing).
//
// Method Overriding means a derived class provides its own implementation of a method that
// was declared virtual (or abstract) in the base class, with the same name and the same
// parameters, using the override keyword.
// Example: ExpressShipment overriding PrintShipment().
//
// In short: overloading happens inside one class and is about different signatures, while
// overriding happens between a base class and a derived class and changes the behavior
// with the same signature.

// b) What is the difference between Static Binding and Dynamic Binding?
// Static Binding (early binding): the method call is resolved at compile time, based on the
// declared type of the variable. Overloaded methods, non-virtual methods, and static
// methods use static binding.
//
// Dynamic Binding (late binding): the method call is resolved at runtime, based on the
// actual type of the object. Overridden virtual methods use dynamic binding.
// Example: a Shipment variable that holds an ExpressShipment object calls
// ExpressShipment.PrintShipment().
#endregion

#region Q2
// a) What is the purpose of the sealed keyword when applied to a class?
// It prevents the class from being inherited. Any class that tries to inherit from a sealed
// class causes a compile error. It is used when the design of the class is final and should
// not be extended, to protect its behavior and make the design clear.
// Example: CompletedShipment.

// b) What is the difference between a sealed class and a sealed method?
// A sealed class cannot be inherited at all.
// A sealed method (it must be an override) cannot be overridden any further by classes that
// derive from the class containing it. The class itself can still be inherited, and its other
// members can still be overridden.

// c) Can a sealed method be overridden? Why?
// No. The sealed keyword on an overriding method stops the chain of overriding: any class
// that inherits from it cannot override that method, and trying to do so gives a compile
// error (CS0239). It is used when a derived class should provide the final implementation
// of a behavior, like GenerateCustomsReport() in PriorityInternationalShipment.
// Also, sealed can only be applied to a method that already overrides a virtual method
// from a base class.
#endregion

#endregion
// a. Driver  /  b. DeliveryCenter  /  c. Assign driver
Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
DeliveryCenter center = new DeliveryCenter();
center.CenterName = "Cairo Center";
center.Driver = driver;

// d, e, f. one of each type
StandardShipment standard = new StandardShipment(
    "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
ExpressShipment express = new ExpressShipment(
    "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Road", 7), 30);
InternationalShipment international = new InternationalShipment(
    "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main Street", 3), "Germany", 100);

// g. Add all
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

// h. PrintAllShipments
center.PrintAllShipments();

// i. DeliveryHelper
Console.WriteLine("==========================================");
Console.WriteLine("Printing Using DeliveryHelper...");
DeliveryHelper.PrintShipmentDetails(standard);
Console.WriteLine("Standard Shipment Printed Successfully.");
DeliveryHelper.PrintShipmentDetails(express);
Console.WriteLine("Express Shipment Printed Successfully.");
DeliveryHelper.PrintShipmentDetails(international);
Console.WriteLine("International Shipment Printed Successfully.");

// j. UpdateWeight 
Console.WriteLine("==========================================");
Console.WriteLine("Updating Weight...");
Console.WriteLine($"Original Weight : {standard.Weight} KG");
standard.WeightUpdate(5);
Console.WriteLine($"Updated Weight : {standard.Weight} KG");
standard.WeightUpdate(5, 0.5m);
Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

// k. Shipment[] mixed types
Console.WriteLine("==========================================");
Console.WriteLine("Printing Using Shipment[]...");
Shipment[] all = { standard, express, international };
foreach (Shipment s in all)
    s.PrintShipment();            

// l. Sealed class + sealed method
Console.WriteLine("==========================================");
PriorityInternationalShipment priority = new PriorityInternationalShipment(
    "SH004", "Camera", 2, 90, new DeliveryAddress("Paris", "Rue 1", 4), "France", 60);
priority.GenerateCustomsReport();   // sealed override

// CompletedShipment is sealed: no class can inherit from it
// class Archived : CompletedShipment { }                          
// class Deeper : PriorityInternationalShipment {
//     public override void GenerateCustomsReport() { }            
// }



public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; } = "";
    public string PhoneNumber { get; set; } = "";

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
public static class  DeliveryHelper {
  public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();

    }

}
public sealed class CompletedShipment : Shipment
{


}

public struct DeliveryAddress
{
    public string city, street;
    public int buildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        this.city = city;
        this.street = street;
        this.buildingNumber = buildingNumber;
    }
    public string GetFullAddress()
    {
        return $"{buildingNumber} {street}, {city}";
    }


}
public class Shipment
{

    private DeliveryAddress destination;
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    public Shipment() { }
    public Shipment(string trackingCode, string description, decimal weight,
                  decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public Shipment(string trackingCode)
    : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
    {
    }


    public DeliveryAddress Destination
    {
        set
        {
            destination = value;
        }
        get => destination;

    }


    public string TrackingCode
    {
        get => trackingCode;

        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }


        }
    }
    public string Description
    {
        get => description;

        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }

    }
    public decimal Weight
    {
        get => weight;
        set
        {
            if (value > 0)
            {
                weight = value;

            }
        }
    }

    public decimal DeliveryFee
    {
        get => deliveryFee;
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;

            }
        }
    }
    public virtual decimal EstimatedCost
    {

        get
        {
            return DeliveryFee + (decimal)(Weight * 5);
        }
    }
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }

    }
    public virtual void PrintShipment()
    {
        Console.WriteLine($"TrackingCode: {TrackingCode} \nWeight : {weight}Kg \nDescription: {Description} \nDestination: {Destination.GetFullAddress()} \nDeliveryFee: {DeliveryFee}EGP \nEstimatedCost: {EstimatedCost} EGP");
    }
    public void WeightUpdate(decimal newValue){
    
            Weight = newValue;
        
    
    
    }
    public void WeightUpdate(decimal newValue, decimal packingWeight)
    {
        if (packingWeight >= 0)
            Weight = newValue + packingWeight;
    }

}
class DeliveryCenter
{

    private Shipment?[] shipments = new Shipment[21];
    public string CenterName { get => field; set { field = value; } }
    public Shipment? this[int index]
    {
        get
        {

            if (index <= 0 || index >= shipments.Length)
            {

                return null;
            }
            return shipments[index];

        }
        set
        {
            if (index >= 1 && index < shipments.Length)
                shipments[index] = value;
        }
    }
    public Driver? Driver { get; set; }

    public Shipment? this[string trackingCode]
    {


        get
        {

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return null;
        }
    }


    public bool AddShipment(Shipment shipment)
    {



        for (int i = 1; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;


    }

    public bool RemoveShipment(string trackingcode)
    {
        for (int i = 1; i <= 20; i++)
        {
            if (shipments[i] != null && trackingcode.Equals(shipments[i].TrackingCode))
            {
                shipments[i] = null;
                return true;
            }



        }
        return false;

    }
   
        public void PrintAllShipments()
    {
        foreach (Shipment? s in shipments)
        {
            s?.PrintShipment();
        }
    

}








}
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight,
                deliveryFee, destination)
    {
    }
    public StandardShipment() { }



    public override decimal EstimatedCost => base.EstimatedCost;
    public override void PrintShipment()
    {
        Console.WriteLine("==========================\n Standard Shipment");
        base.PrintShipment();
    }


}
public class ExpressShipment : Shipment
{
    public decimal ExtraFee
    {
        get => field;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("enter a valid value");
                field = 0;
            }
            else
            {
                field = value;
            }
        }
    }
    public ExpressShipment() { }
    public ExpressShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight,
                deliveryFee, destination)
    {
        ExtraFee = extraFee;

    }


    public override decimal EstimatedCost
    {

        get
        {
            return DeliveryFee + (decimal)(Weight * 5) + ExtraFee;
        }
    }
    public override void PrintShipment()
    {
        Console.WriteLine("==========================\n Express Shipment");

        base.PrintShipment();
        Console.WriteLine($"ExtraFee: {ExtraFee} EGP");
    }



}

public class InternationalShipment : Shipment
{
    public InternationalShipment() { }
    public string DestinationCountry
    {
        get => field;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {

                field = value;

            }
            else throw new ArgumentException("Destination country cannot be null, empty, or whitespace.", nameof(value));

        }
    }
    public decimal CustomsFee
    {
        get => field;
        set
        {
            if (value >= 0)
            {
                field = value;
            }
            else throw new ArgumentOutOfRangeException(nameof(value), "Customs fee must be >= 0.");


        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
    : base(trackingCode, description, weight,
                deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }



    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
    public override void PrintShipment()
    {
        Console.WriteLine("==========================\n International Shipment");

        base.PrintShipment();
        Console.WriteLine($"DestinationCountry: {DestinationCountry} , CustomsFee: {CustomsFee} EGP");
    }
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("--- Customs Report ---");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Destination   : {DestinationCountry}");
        Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
    }

}
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                         decimal deliveryFee, DeliveryAddress destination,
                                         string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination,
               destinationCountry, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("--- Priority Customs Report ---");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Destination   : {DestinationCountry}");
        Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
        Console.WriteLine("Fast-track clearance applied.");
    }
}
static class Input
{
    public static string ReadText(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            Console.WriteLine("Invalid input. It cannot be empty.");
        }
    }

    public static int ReadInt(string label, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(label);
            if (int.TryParse(Console.ReadLine(), out int value) && value > min && value <= max)
                return value;
            Console.WriteLine("Invalid input. Enter a valid whole number.");
        }
    }

    public static decimal ReadDecimal(string label, decimal min = decimal.MinValue)
    {
        while (true)
        {
            Console.Write(label);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= min)
                return value;
            Console.WriteLine("Invalid input. Enter a valid number.");
        }
    }

    public static double ReadDouble(string label, double min = double.MinValue)
    {
        while (true)
        {
            Console.Write(label);
            if (double.TryParse(Console.ReadLine(), out double value) && value >= min)
                return value;
            Console.WriteLine("Invalid input. Enter a valid number.");
        }
    }
}