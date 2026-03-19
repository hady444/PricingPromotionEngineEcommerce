using DAL.Models.Enums;

namespace BLL.ViewModels
{
    public class OrderVM
    {
        public string UserId { get; set; }
        public Decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
    }
}
