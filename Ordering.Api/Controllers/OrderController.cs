using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ordering.Api.OrderDto;
using Ordering.Domain.Enum;
using Ordering.Domain.OrderAggregate;
using Ordering.Infrastructure.Context;
using Ordering.Infrastructure.EventBus;

namespace Ordering.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController  : ControllerBase
    {
        private readonly OrderContext _context;
        private readonly IPublishEndpoint _publishEndpoint; // MassTransit publisher for events
        public OrderController(OrderContext context, IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
        }
        // POST: api/Orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto orderDto)
        {
            if (orderDto == null || orderDto.Items == null || orderDto.Items.Count == 0)
            {
                return BadRequest("Order must have at least one item.");
            }
            // Create Order aggregate from DTO
            var order = new Order
            {
                BuyerId = orderDto.BuyerId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                ShippingAddress = orderDto.ShippingAddress
            };
            // Add items to order
            foreach (var item in orderDto.Items)
            {
                order.AddItem(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity);
            }
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();  // Save order (and items) to database
                                                // Publish an integration event for the new order (for Payment service, etc.)
            var orderCreatedEvent = new OrderCreatedEvent  // define event with necessary info
            {
                OrderId = order.Id,
                BuyerId = order.BuyerId,
                Total = order.TotalPrice,
                Items = order.OrderItems.Select(i => new OrderCreatedEvent.Item
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                OccurredOn = DateTime.UtcNow
            };
            await _publishEndpoint.Publish(orderCreatedEvent);
            // Return 201 Created with order ID
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new { order.Id });
        }
        // GET: api/Orders/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Orders
                                      .Include(o => o.OrderItems)
                                      .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
                return NotFound();
            // You might normally map to a DTO to return, but for brevity return the order
            return Ok(order);
        }
    }
}
