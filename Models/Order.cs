namespace Chucks_Kitchen.Models
{
        public class Order
        {
            public int Id { get; set; }
            public int CustomerId { get; set; }

            // Navigation property to link to the User
            public User? Customer { get; set; }

            public decimal TotalAmount { get; set; }
            public OrderStatus Status { get; set; } = OrderStatus.Pending;
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            // Simplified items list for the MVP
            public List<OrderItem> OrderItems { get; set; } = new();
        }

        public class OrderItem
        {
            public int Id { get; set; }
            public int FoodItemId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; } // Capture price at time of order
        }
}
