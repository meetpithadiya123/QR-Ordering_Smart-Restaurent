using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int RestaurantOrderId { get; set; }

        public int? MenuItemId { get; set; }

        [Required]
        [StringLength(100)]
        public string ItemName { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        [Range(1, 99)]
        public int Quantity { get; set; }

        public decimal LineTotal { get; set; }

        public RestaurantOrder? RestaurantOrder { get; set; }

        public MenuItem? MenuItem { get; set; }
    }
}
