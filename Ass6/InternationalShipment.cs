public class InternationalShipment : Shipment
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee = 0;

    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination,
                                 string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
    }

    public override string ShipmentType
    {
        get { return "International Shipment"; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine("Tracking Code       : " + TrackingCode);
        Console.WriteLine("Description         : " + Description);
        Console.WriteLine("Weight              : " + Weight + " KG");
        Console.WriteLine("Delivery Fee        : " + DeliveryFee + " EGP");
        Console.WriteLine("Destination Country : " + DestinationCountry);
        Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");
        Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }
}
