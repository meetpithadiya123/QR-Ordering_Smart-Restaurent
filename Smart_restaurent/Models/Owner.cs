using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    public class Owner
    {
        [Key]
        public int OwnerId { get; set; }

        [Required]
        [MaxLength(60)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "Restaurant Owner";

        [MaxLength(40)]
        public string Role { get; set; } = "Owner";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
