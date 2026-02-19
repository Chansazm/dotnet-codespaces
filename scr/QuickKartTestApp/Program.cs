namespace QuickKartTestApp;

internal class Program
{
    public static void Main(string[] args)
    {
        Customer customerOne = new Customer(
            1001,
            "John Doe",
            "john@gmail.com",
            9876543210,
            "123 Main St"
        );

        customerOne.DeliveryAddresses = new List<string>
        {
            "456 Elm St",
            "789 Oak St"
        };

        Purchase purchaseOne = new Purchase(
            2001,
            1001,
            3001,
            2,
            500.00m,
            DateTime.Now
        );

        decimal productPrice = 250.00m;
        decimal totalBill = purchaseOne.CalculateTotalPrice(customerOne, productPrice);

        Console.WriteLine($"Total Bill for {customerOne.CustomerName}: {totalBill:C}");
    }
}
