using DataLayerPerfume;
using DataLayerPerfume.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BusinessLayerPerfume
{
    public class ProductAttributes
    {
        public string? Size { get; set; }
        public string? Concentration { get; set; }
    }
    public class OrderDto
    {
        public int OrderId { get; set; }
        public enOrderStatus Status { get; set; }
        public UserDto User { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public PaymentDto? LastPayment { get; set; }

        public OrderDto(int orderId, enOrderStatus status, UserDto user, List<OrderItemDto> items, PaymentDto? lastPayment)
        {
            OrderId = orderId;
            Status = status;
            User = user;
            Items = items;
            LastPayment = lastPayment;
        }
    }

    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public enPaymentStatus Status { get; set; }
        public DateTime PaymentDate { get; set; }

        public PaymentDto(decimal amount, enPaymentStatus status, DateTime paymentDate)
        {
            Amount = amount;
            Status = status;
            PaymentDate = paymentDate;
        }
    }

    public class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public string ProductDescriptionSnapshot { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }

        public OrderItemDto(int orderItemId, string productDescriptionSnapshot, decimal unitPrice, int quantity)
        {
            OrderItemId = orderItemId;
            ProductDescriptionSnapshot = productDescriptionSnapshot;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDto>> GetAll()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .Include(o => o.Payments)
                .OrderBy(o => o.OrderId)
                .ToListAsync();

            return orders.Select(o => GetOrderDto(o)).ToList();
        }

        public async Task<OrderDto?> GetById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return null;

            return GetOrderDto(order);
        }

        private OrderDto GetOrderDto(Order order)
        {
            var lastPayment = order.Payments
                .OrderByDescending(p => p.PaymentDate)
                .FirstOrDefault();

            return new OrderDto(
                order.OrderId,
                order.Status,
                new UserDto(order.User.UserId, order.User.FullName, order.User.Email, order.User.PhoneNumber, order.User.Role),
                order.Items.Select(i => new OrderItemDto(
                    i.OrderItemId,
                    i.ProductDescriptionSnapshot,
                    i.UnitPrice,
                    i.Quantity
                )).ToList(),
                lastPayment == null ? null : new PaymentDto(lastPayment.Amount, lastPayment.Status, lastPayment.PaymentDate)
            );
        }


        public async Task<OrderDto?> CheckOut(int cartId)
        {
            var cart = await _context.Carts
               .Include(c => c.Items)
               .ThenInclude(i => i.ProductVariant)
               .ThenInclude(v => v.Product)
               .FirstOrDefaultAsync(c=>c.CartId == cartId);

            if (cart== null ) return null;
            if(cart.Items.Count==0) return null;

            var OverFlow = cart.Items.Any(i => i.Quantity > i.ProductVariant.StockQuantity);
            if (OverFlow) return null;

            var order = new Order()
            {
                Status=enOrderStatus.Pending,
                UserId=cart.UserId,
            };
            _context.Orders.Add(order);

            
            decimal totalPrice = 0;
           
            foreach (var item in cart.Items)
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var attributes = JsonSerializer.Deserialize<ProductAttributes>(item.ProductVariant.AttributesJson,options);
                var cleanDescription = $"{item.ProductVariant.Product.Name} - {attributes?.Size} - {attributes?.Concentration}";
                var orderItem = new OrderItem()
                {
                    Order=order,
                    ProductVariant = item.ProductVariant,
                    Quantity=item.Quantity,
                    UnitPrice=item.ProductVariant.Price,
                    ProductDescriptionSnapshot = cleanDescription,
                };
                totalPrice+=orderItem.UnitPrice * orderItem.Quantity;

                _context.OrderItems.Add(orderItem);
                item.ProductVariant.StockQuantity-=item.Quantity;
                _context.CartItems.Remove(item);
            }

            

            var payment = new Payment()
            {
                Order=order,
                Amount=totalPrice,
                PaymentDate=DateTime.Now,
                Status=enPaymentStatus.Success
            };
            _context.Payments.Add(payment); 

            await _context.SaveChangesAsync();

            return await GetById(order.OrderId);
        }

        public async Task<OrderDto?> UpdateStatus(int orderId, enOrderStatus newStatus)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
                return null;

            order.Status = newStatus;
            await _context.SaveChangesAsync();

            return await GetById(orderId);
        }
    }
}
