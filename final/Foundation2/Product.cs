class Product
{
    // attributes
    private string _name;
    private string _productID;
    private int _price;
    private int _quantity;
    private int _totalPrice;

    // behaviors
    public Product(string name, string id, int price, int quantity)
    {
        _name = name;
        _productID = id;
        _price = price;
        _quantity = quantity;
    }
    public int CalculatePrice()
    {
        _totalPrice = _price * _quantity;
        return _totalPrice;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetProductID()
    {
        return _productID;
    }
}