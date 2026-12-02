public class DeliveryCenter
{
    private const int Capacity = 20;
    private Shipment[] _shipments = new Shipment[Capacity];

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < Capacity)
                return _shipments[index];
            return null; 
        }
        set
        {
            if (index >= 0 && index < Capacity)
                _shipments[index] = value;
           
        }
    }

    
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    return _shipments[i];
            }
            return null; 
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false; 
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] != null)
                _shipments[i].PrintShipment();
        }
    }
}
