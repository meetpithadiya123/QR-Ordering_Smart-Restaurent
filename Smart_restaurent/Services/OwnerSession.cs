using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class OwnerSession
    {
        public bool IsAuthenticated { get; private set; }

        public int OwnerId { get; private set; }

        public string Username { get; private set; } = string.Empty;

        public string FullName { get; private set; } = string.Empty;

        public string Role { get; private set; } = string.Empty;

        public void SignIn(Owner owner)
        {
            IsAuthenticated = true;
            OwnerId = owner.OwnerId;
            Username = owner.Username;
            FullName = owner.FullName;
            Role = owner.Role;
        }

        public void SignOut()
        {
            IsAuthenticated = false;
            OwnerId = 0;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }
    }
}
