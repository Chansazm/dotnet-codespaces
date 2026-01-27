namespace QuickKartTestApp;

public class Customer
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public long CustomerMobile { get; set; }
    public string ContactAddress { get; set; }

    public List<string> DeliveryAddresses { get; set; }

    public Customer(int customerId, string customerName, string customerEmail, long customerMobile, string contactAddress)
    {
        CustomerId = customerId;
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        CustomerMobile = customerMobile;
        ContactAddress = contactAddress;
        DeliveryAddresses = new List<string>();
    }

    public string AddDeliveryAddress(string address)
    {
        DeliveryAddresses.Add(address);
        return "Delivery Address Added Successfully";
    }
}
