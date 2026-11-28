using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    public class RestaurantOrder
    {
        public int RestaurantOrderId { get; set; }

        [Required]
        [StringLength(30)]
        public string OrderNumber { get; set; } = string.Empty;

        public int CounterId { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderedAtUtc { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Placed";

        public decimal Subtotal { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public Counter? Counter { get; set; }

        public Customer? Customer { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
