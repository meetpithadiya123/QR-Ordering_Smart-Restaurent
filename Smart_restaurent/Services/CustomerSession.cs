
namespace Smart_restaurant.Services
{
    public class CustomerSession
    {
        // Customer database identity
        public int CustomerId { get; set; }

        // Customer details
        public string Name { get; set; } = "";

        public string Mobile { get; set; } = "";

        public int Guests { get; set; } = 1;

        // Verified counter details
        public int CounterId { get; set; }

        public string CounterName { get; set; } = "";
    }
}
