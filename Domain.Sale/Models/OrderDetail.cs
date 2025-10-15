// File: OrderDetail.cs
// POCO model without DataAnnotations
namespace Sale.Domain.Models
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }

        public int ProductID { get; set; }
        public string ProductName { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // Computed in memory; not mapped explicitly
        public decimal LineTotal => Quantity * UnitPrice;

        // Navigation
        public Order Order { get; set; }
    }
}