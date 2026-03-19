using DAL.Models.Enums;

namespace BLL.ViewModels
{
    // ── Request DTOs ──────────────────────────────────────────────────────────

    public class CreateOrderVM
    {
        public List<OrderItemVM> Items { get; set; }
    }

    public class OrderItemVM
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateOrderStatusVM
    {
        public OrderStatus Status { get; set; }
    }

    // ── Response DTOs ─────────────────────────────────────────────────────────

    public class OrderCreatedResponseVM
    {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

    public class OrderDetailResponseVM
    {
        public int OrderId { get; set; }
        public List<OrderItemDetailVM> Items { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

    public class OrderItemDetailVM
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
