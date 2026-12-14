class Customer
{
    // attributes
    private string _name;
    private Address _address;

    // behaviors

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }
    public bool IsLocal()
    {
        return _address.IsLocal();
    }

    public string GetName()
    {
        return _name;
    }
    public string GetAddress()
    {
        string address = _address.GetAddressString();
        return address;
    }
}