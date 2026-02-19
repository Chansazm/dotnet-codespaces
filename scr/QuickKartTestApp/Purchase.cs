namespace QuickKartTestApp
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime PurchaseDate { get; set; }

        public Purchase(int purchaseId, int customerId, int productId, int quantity, decimal totalPrice, DateTime purchaseDate)
        {
            PurchaseId = purchaseId;
            CustomerId = customerId;
            ProductId = productId;
            Quantity = quantity;
            TotalPrice = totalPrice;
            PurchaseDate = purchaseDate;
        }

        public decimal CalculateTotalPrice(Customer customer, decimal productPrice)
    {
        decimal discountPercentage = customer.GetDiscountPercentage();

        decimal total = productPrice * Quantity;
        decimal discount = total * discountPercentage;

        return total - discount;
    }

    }
    
}