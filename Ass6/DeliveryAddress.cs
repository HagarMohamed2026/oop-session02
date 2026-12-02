public struct DeliveryAddress
{
    public string Street { get; set; }
    public string City { get; set; }
    public int BuildingNumber {  get; set;}
    public DeliveryAddress(string street, string city,int buildingNumber):this()
    {
        Street = street;
        City = city;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
       return $"{BuildingNumber},{Street}, {City}";
    } 
}
