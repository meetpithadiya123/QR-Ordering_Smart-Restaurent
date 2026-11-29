
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;
using System.Text.RegularExpressions;

namespace Smart_restaurant.Services
{
    public class CustomerService
    {
        private readonly IDbContextFactory<ApplicationDbContext>
            _contextFactory;

        public CustomerService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Save a new customer or reuse an existing customer
        // based on their mobile number.
        public async Task<int> SaveOrGetCustomerAsync(
            string name,
            string mobile,
            int guests)
        {
            string cleanName = name.Trim();
            string cleanMobile = mobile.Trim();

            // Server-side validation
            if (cleanName.Length < 2 || cleanName.Length > 60)
            {
                throw new InvalidOperationException(
                    "Name must contain between 2 and 60 characters.");
            }

            if (!Regex.IsMatch(cleanMobile, @"^[0-9]{10}$"))
            {
                throw new InvalidOperationException(
                    "Enter a valid 10 digit mobile number.");
            }

            if (guests < 1 || guests > 6)
            {
                throw new InvalidOperationException(
                    "Guest count must be between 1 and 6.");
            }

            await using var db =
                await _contextFactory.CreateDbContextAsync();

            try
            {
                // Check whether this mobile number already exists.
                var existingCustomer = await db.Customers
                    .FirstOrDefaultAsync(c => c.Mobile == cleanMobile);

                if (existingCustomer != null)
                {
                    // Update the existing customer's latest details.
                    existingCustomer.Name = cleanName;
                    existingCustomer.Guests = guests;

                    await db.SaveChangesAsync();

                    return existingCustomer.CustomerId;
                }

                // Create a new customer.
                var newCustomer = new Customer
                {
                    Name = cleanName,
                    Mobile = cleanMobile,
                    Guests = guests,
                    CreatedAtUtc = DateTime.UtcNow
                };

                db.Customers.Add(newCustomer);

                await db.SaveChangesAsync();

                return newCustomer.CustomerId;
            }
            catch (SqlException ex) when (IsDatabaseBusy(ex))
            {
                // A timeout or deadlock is a database problem, not a
                // validation problem. Surface a short, friendly message
                // instead of the raw SQL Server exception text.
                throw new InvalidOperationException(
                    "The restaurant database is busy right now. " +
                    "Please try again in a moment.",
                    ex);
            }
        }

        // SQL Server error numbers that mean "try again later".
        private static bool IsDatabaseBusy(SqlException ex)
        {
            return ex.Number == -2      // execution timeout
                || ex.Number == 1205    // deadlock victim
                || ex.Number == 1222;   // lock request timeout
        }
    }
}
