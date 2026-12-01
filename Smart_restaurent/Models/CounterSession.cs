using System.ComponentModel.DataAnnotations;

namespace Smart_restaurant.Models
{
    // One stay at a table: opened when a customer sits down and closed
    // when the owner marks the counter free.
    public class CounterSession
    {
        public int CounterSessionId { get; set; }

        public int CounterId { get; set; }

        public int? CustomerId { get; set; }

        public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? EndedAtUtc { get; set; }

        public int OrderCount { get; set; }

        public decimal TotalAmount { get; set; }

        public Counter? Counter { get; set; }

        public Customer? Customer { get; set; }
    }
}
