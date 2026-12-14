class Order
{
    // attributes
    private List<Product> _products;
    private Customer _customer;
    private int _shippingCost;
    private int _totalCost;

    // behaviors
    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }
    public int CalculateCost()
    {
        int cost = 0;
        foreach (Product product in _products)
        {
            int price = product.CalculatePrice();
            cost += price;
        }

        bool local = _customer.IsLocal();

        if (local == true)
        {
            _shippingCost = 5;
        }
        else
        {
            _shippingCost = 35;
        }

        _totalCost = cost + _shippingCost;

        return _totalCost;
    }
    public void GetPackingLabel()
    {
        foreach (Product product in _products)
        {
            string name = product.GetName();
            string productID = product.GetProductID();
            Console.WriteLine($"{name}: {productID}");
        }
    }
    public void GetShippingLabel()
    {
        string name = _customer.GetName();
        string address = _customer.GetAddress();
        Console.WriteLine(name);
        Console.WriteLine(address);
    }
}