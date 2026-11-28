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

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<RestaurantOrder> Orders { get; set; }
            = new List<RestaurantOrder>();
    }
}
