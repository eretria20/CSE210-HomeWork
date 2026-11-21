using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: Customer in the USA ($5 shipping)
        Address address1 = new Address("504 Central Avenue", "Great Falls", "Montana", "USA");
        Customer customer1 = new Customer("Melissa Johnson", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Camera Drone", "DR-700", 299.99, 1));
        order1.AddProduct(new Product("Extra Drone Battery", "DB-102", 45.00, 2));
        order1.AddProduct(new Product("USB-C Cable", "UC-309", 9.99, 3));

        Console.WriteLine("=========================================");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"\nTotal Price: ${order1.CalculateTotalCost():F2}");
        Console.WriteLine("=========================================\n");

        // Order 2: International Customer ($35 shipping)
        Address address2 = new Address("10 Ikot Ekpene Road", "Uyo", "Akwa Ibom", "Nigeria");
        Customer customer2 = new Customer("Affiong Udeme", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Noise-Canceling Headphones", "NC-404", 199.99, 1));
        order2.AddProduct(new Product("Laptop Stand", "LS-512", 34.50, 2));

        Console.WriteLine("=========================================");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"\nTotal Price: ${order2.CalculateTotalCost():F2}");
        Console.WriteLine("=========================================");
    }
}
