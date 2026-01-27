using System;

namespace QuickKartTestApp;

internal class Program
{
    static void Main(string[] args)
    {
        Customer customer = new Customer(1001, "John Doe", "john@gmail.com", 9876543210, "123 Main St");
        Console.WriteLine("Customer 1 Created Successfully");

        Customer customer2 = new Customer(1002, "Jane Smith", "jane@gmail.com", 8765432109, "456 Elm St");
        Console.WriteLine("Customer 2 Created Successfully");

        Customer customer3 = new Customer(1003, "Alice Johnson", "alice@gmail.com", 7654321098, "789 Oak St");
        Console.WriteLine("Customer 3 Created Successfully");

        Console.WriteLine(customer.AddDeliveryAddress("321 Maple Ave"));
        Console.WriteLine(customer2.AddDeliveryAddress("654 Pine Rd"));
        Console.WriteLine(customer3.AddDeliveryAddress("987 Cedar Blvd"));
    }
}
