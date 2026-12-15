class Address
{
    // attributes
    private string _street;
    private string _city;
    private string _state;

    // behaviors
    public Address(string street, string city, string state)
    {
        _street = street;
        _city = city;
        _state = state;
    }
    public string GetAddressString()
    {
        string addressString = $"{_street}, {_city}, {_state}";
        return addressString;
    }
}