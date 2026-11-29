using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class OwnerAuthService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _factory;

        public OwnerAuthService(IDbContextFactory<ApplicationDbContext> factory)
        {
            _factory = factory;
        }

        // Ensure the Owners table and default owner account (owner / owner123) exist in SQL Server.
        public async Task EnsureDefaultOwnerAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            await db.Database.ExecuteSqlRawAsync(@"
                IF OBJECT_ID(N'dbo.Owners', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Owners] (
                        [OwnerId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [Username] NVARCHAR(60) NOT NULL,
                        [PasswordHash] NVARCHAR(256) NOT NULL,
                        [FullName] NVARCHAR(100) NOT NULL,
                        [Role] NVARCHAR(40) NOT NULL,
                        [IsActive] BIT NOT NULL,
                        [CreatedAtUtc] DATETIME2 NOT NULL
                    );
                    CREATE UNIQUE INDEX [IX_Owners_Username] ON [dbo].[Owners]([Username]);
                END");

            bool exists = await db.Owners
                .AsNoTracking()
                .AnyAsync(o => o.Username == "owner");

            if (!exists)
            {
                db.Owners.Add(new Owner
                {
                    Username = "owner",
                    PasswordHash = HashPassword("owner123"),
                    FullName = "Restaurant Owner",
                    Role = "Owner",
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                });

                await db.SaveChangesAsync();
            }
        }

        // Verify owner username and password against the database.
        public async Task<Owner?> VerifyLoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            string cleanUsername = username.Trim();

            await using var db = await _factory.CreateDbContextAsync();

            var owner = await db.Owners
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.Username == cleanUsername &&
                    o.IsActive);

            if (owner == null)
            {
                return null;
            }

            return VerifyPassword(password, owner.PasswordHash)
                ? owner
                : null;
        }

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100_000,
                HashAlgorithmName.SHA256,
                32
            );

            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            string[] parts = storedHash.Split('.');
            if (parts.Length != 2)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expectedHash = Convert.FromBase64String(parts[1]);

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    100_000,
                    HashAlgorithmName.SHA256,
                    32
                );

                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
