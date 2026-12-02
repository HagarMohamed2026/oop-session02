public class Shipment
{
    private string _trackingCode = "Unknown";
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    public string TrackingCode
    {
        get => _trackingCode;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
                   }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }  
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
       private set
        {
            if (value >= 0)
                _deliveryFee = value;
         }
    }

    public DeliveryAddress Destination { get; set; } = new DeliveryAddress("Unknown", "Unknown", 0);

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public virtual string ShipmentType
    {
        get { return "Shipment"; }
    }

    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
    }

  
    public Shipment(string trackingCode, string description, decimal weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine("Tracking Code:"+ TrackingCode);
        Console.WriteLine("Description:"+ Description);
        Console.WriteLine("Weight:"+ Weight + " KG");
        Console.WriteLine("Delivery Fee:"+ DeliveryFee + " EGP");
        Console.WriteLine("Estimated Cost:"+ EstimatedCost + " EGP");
        Console.WriteLine();
        Console.WriteLine("-----------------------------------");
        Console.WriteLine();
    }

    
}




