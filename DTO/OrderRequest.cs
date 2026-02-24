namespace Chucks_Kitchen.DTOs
{
    public class OrderRequest
    {
        public int CustomerId { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderItemRequest
    {
        public int FoodItemId { get; set; }
        public int Quantity { get; set; }
    }
}