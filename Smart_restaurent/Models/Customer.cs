using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required]
        [StringLength(60)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string Mobile { get; set; } = string.Empty;

        [Range(1, 6)]
        public int Guests { get; set; } = 1;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<RestaurantOrder> Orders { get; set; }
            = new List<RestaurantOrder>();
    }
}
