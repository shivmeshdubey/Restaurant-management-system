using ECommerce.Domain.Enum;
using TequilasRestaurant.Models;

namespace TequilasRestaurant.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? UserID { get; set; }
        public ApplicationUser? User { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

        public Order()
        {
            OrderItems = new List<OrderItem>();
            //OrderDate = DateTime.Now;
        }
    }
}