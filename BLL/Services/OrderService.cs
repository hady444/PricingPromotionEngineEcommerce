using BLL.Interfaces;
using BLL.ViewModels;
using DAL.Models;
using DAL.Models.Enums;
using DAL.Repository.Interface;

namespace BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IPricingService _pricingService;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, IPricingService pricingService)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _pricingService = pricingService;
        }

        public async Task<OrderCreatedResponseVM> CreateAsync(CreateOrderVM model, string userId)
        {
            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                OrderItems = new List<OrderItem>()
            };

            decimal totalAmount = 0;

            foreach (var item in model.Items)
            {
                var priceData = await _pricingService.CalculateAsync(item.ProductId, userId);

                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null && product.Stock >= item.Quantity)
                {
                    product.Stock -= item.Quantity;
                    _productRepository.Update(product);

                    var lineTotal = priceData.FinalPrice * item.Quantity;
                    totalAmount += lineTotal;

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = priceData.FinalPrice,
                        TotalPrice = lineTotal
                    });
                }
            }

            order.TotalAmount = totalAmount;
            await _orderRepository.AddAsync(order);
            
            // Sharing SaveChanges context via generic repository or explicitly saving Order Repository
            await _orderRepository.SaveChangesAsync();

            return new OrderCreatedResponseVM
            {
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString().ToLower()
            };
        }

        public async Task<OrderDetailResponseVM> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetOrderWithItemsAsync(id);
            if (order == null) return null;

            return new OrderDetailResponseVM
            {
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString().ToLower(),
                Items = order.OrderItems.Select(i => new OrderItemDetailVM
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                }).ToList()
            };
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order != null && Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                order.Status = orderStatus;
                order.UpdatedAt = DateTime.UtcNow;
                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();
            }
        }
    }
}
