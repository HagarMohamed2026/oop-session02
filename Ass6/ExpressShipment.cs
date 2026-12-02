public class ExpressShipment : Shipment
{
    private decimal _extraFee = 0;

    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + ExtraFee; }
    }

    public override string ShipmentType
    {
        get { return "Express Shipment"; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Weight        : " + Weight + " KG");
        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }
}