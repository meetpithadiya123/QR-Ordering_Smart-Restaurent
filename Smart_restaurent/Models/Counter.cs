using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    public class Counter
    {
        public int CounterId { get; set; }

        [Required]
        [StringLength(50)]
        public string CounterName { get; set; } = string.Empty;

        [Required]
        [StringLength(64)]
        public string QrToken { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Current table occupancy, controlled by the owner.
        public bool IsOccupied { get; set; }

        public int? OccupiedByCustomerId { get; set; }

        public DateTime? OccupiedSinceUtc { get; set; }

        public Customer? OccupiedByCustomer { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<RestaurantOrder> Orders { get; set; }
            = new List<RestaurantOrder>();

        public ICollection<CounterSession> Sessions { get; set; }
            = new List<CounterSession>();
    }
}
