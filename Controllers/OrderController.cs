using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Chucks_Kitchen.Models;
using Chucks_Kitchen.DTOs;

namespace Chucks_Kitchen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(OrderRequest request)
        {
            decimal totalBill = 0;
            var newOrder = new Order
            {
                CustomerId = request.CustomerId,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                OrderItems = new List<OrderItem>()
            };

            // Process each item in the cart
            foreach (var itemRequest in request.Items)
            {
                var food = await _context.FoodItems.FindAsync(itemRequest.FoodItemId);

                // Edge Case: Food item doesn't exist or is unavailable
                if (food == null || !food.IsAvailable)
                {
                    return BadRequest($"Item with ID {itemRequest.FoodItemId} is no longer available.");
                }

                totalBill += food.Price * itemRequest.Quantity;

                newOrder.OrderItems.Add(new OrderItem
                {
                    FoodItemId = food.Id,
                    Quantity = itemRequest.Quantity,
                    UnitPrice = food.Price // Lock in the price at time of purchase
                });
            }

            newOrder.TotalAmount = totalBill;
            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Order placed!", OrderId = newOrder.Id, Total = totalBill });

        }
        // 2. PUT: /api/order/{id}/status
        // This allows the kitchen to update the order status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus newStatus)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound($"Order #{id} not found.");
            }

            // Engineering Logic: Don't allow updates to "Cancelled" or "Completed" orders
            if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
            {
                return BadRequest("Cannot change status of an order that is already finalized.");
            }

            order.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Order #{id} updated to {newStatus}", CurrentStatus = order.Status.ToString() });
        }

        // 3. GET: /api/order/active
        // This lets Mr. Chuks see all orders that aren't finished yet
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveOrders()
        {
            var activeOrders = await _context.Orders
                .Where(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled)
                .Include(o => o.OrderItems) // This "joins" the order with its food items
                .ToListAsync();

            return Ok(activeOrders);
        }
    }
}