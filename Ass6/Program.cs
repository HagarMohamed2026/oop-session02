//Q1:
//a)
//class: reference type,stored in Heap,supports inheritance,provides default constructor if none defined,used in complex data.
//struct: value type,stored in Stack, does not support inheritance,default constructor always exist,used in small or simple data.

//b)because classes support inheritance,classes are reference type stored in Heap,so passing them copies only the reference not the whole data.
//classes allow shared data,many parts of the app can work on the same object.
//classes can be null,and are suitable for complex data and behavior.
//struct is copied by value each time,which is expensive for large data,so it is better for small or simple data only.


//Q2:
//a) Shipment

//b) ExpressShipment

//c)ExpressShipment inherits TrackingCode from Shipment.

//d)because without inheritance we repeat the same code in every class.
// if we change the parent, all child classes change automatically.
//so the code is shorter, easier to edit, and has fewer mistakes.



//Part2:
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Delivery Center Name:");
        string centerName = Console.ReadLine();
        DeliveryCenter center = new DeliveryCenter(centerName);

        DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir Street", 15);

        StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address);
        ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address, 30);
        InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, address, "Germany", 100);

        Console.WriteLine();
        if (center.AddShipment(standard))
            Console.WriteLine("Shipment Added Successfully.");
        else
            Console.WriteLine("Delivery center is full.");

        if (center.AddShipment(express))
            Console.WriteLine("Shipment Added Successfully.");
        else
            Console.WriteLine("Delivery center is full.");

        if (center.AddShipment(international))
            Console.WriteLine("Shipment Added Successfully.");
        else
            Console.WriteLine("Delivery center is full.");

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("Delivery Center : " + center.CenterName);
        Console.WriteLine("========================================");
        center.PrintAllShipments();

        Shipment found = center["SH001"];
      

        Console.WriteLine("\nEnter Tracking Code to Remove:");
        string removeCode = Console.ReadLine();
        if (center.RemoveShipment(removeCode))
            Console.WriteLine("\nShipment Removed Successfully.");
        else
            Console.WriteLine("\nShipment Not Found.");

       
        Console.WriteLine("========================================");
        Console.WriteLine("Remaining Shipments");
        Console.WriteLine("========================================");
        center.PrintAllShipments();
    }


}