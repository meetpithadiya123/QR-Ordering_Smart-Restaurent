using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(60)]
        public string CategoryName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<MenuItem> MenuItems { get; set; }
            = new List<MenuItem>();
    }
}
