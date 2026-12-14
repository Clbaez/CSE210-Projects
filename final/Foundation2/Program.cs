using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("Federal Street", "Innsmouth", "Massachusetts", "USA");
        Address address2 = new Address("221B Baker Street", "London", "England", "UK");

        Customer customer1 = new Customer("Robert Olmstead", address1);
        Customer customer2 = new Customer("Sherlock Holmes", address2);

        Product product1 = new Product("Canned Fish", "CnFsh121", 3, 10);
        Product product2 = new Product("Kerosene Can (1 gallon)", "Ksgl33", 6, 2);
        Product product3 = new Product("Leather Gloves", "GlMd12", 8, 1);

        Product product4 = new Product("Cherrywood Pipe", "PChW4", 40, 1);
        Product product5 = new Product("Magnifying Glass", "MgnGL9", 25, 1);
        Product product6 = new Product("Vintage Camera", "CmVnt45", 100, 1);

        List<Product> productList1 = new List<Product>();
        List<Product> productList2 = new List<Product>();

        productList1.Add(product1);
        productList1.Add(product2);
        productList1.Add(product3);

        productList2.Add(product4);
        productList2.Add(product5);
        productList2.Add(product6);

        Order order1 = new Order(productList1, customer1);
        Order order2 = new Order(productList2, customer2);

        Console.WriteLine("Order 1");
        order1.GetPackingLabel();
        order1.GetShippingLabel();
        Console.WriteLine($"Total cost: ${order1.CalculateCost()}");
        Console.WriteLine();

        Console.WriteLine("Order 2");
        order2.GetPackingLabel();
        order2.GetShippingLabel();
        Console.WriteLine($"Total cost: ${order2.CalculateCost()}");
        Console.WriteLine();
    }
}