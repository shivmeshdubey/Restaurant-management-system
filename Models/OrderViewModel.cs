namespace TequilasRestaurant.Models
{
    public class OrderViewModel
    {
        public decimal TotalAmount { get; set; }
        public List<OrderViewModelItem> OrderItems { get; set; } 
        public IEnumerable<Product> Products { get; set; }

    }
}
