class Address
{
    // attributes
    private string _street;
    private string _city;
    private string _state;
    private string _country;

    // behaviors
    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }
    public bool IsLocal()
    {
        bool local = true;
        if (_country == "USA")
        {
            local = true;
        }
        else
        {
            local = false;
        }
        return local;
    }
    public string GetAddressString()
    {
        string addressString = $"{_street}\n{_city}, {_state}\n{_country}";
        return addressString;
    }
}