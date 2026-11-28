
using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    public class WaiterCall
    {
        public int WaiterCallId { get; set; }

        public int RestaurantOrderId { get; set; }

        public int CustomerId { get; set; }

        public int CounterId { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public RestaurantOrder? RestaurantOrder { get; set; }

        public Customer? Customer { get; set; }

        public Counter? Counter { get; set; }
    }
}
