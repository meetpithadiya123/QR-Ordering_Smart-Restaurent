
using Microsoft.EntityFrameworkCore;
using QRCoder;
using Smart_restaurant.Data;
using Smart_restaurant.Models;
using System.Security.Cryptography;

namespace Smart_restaurant.Services
{
    public class CounterQrService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CounterQrService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Generate a secure random QR token
        private string GenerateToken()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(32);

            return Convert.ToHexString(randomBytes).ToLowerInvariant();
        }

        // Create six counters if they do not already exist
        public async Task<List<CounterQrViewModel>> GenerateSixQrCodesAsync(
            string baseUrl)
        {
            await using var db =
                await _contextFactory.CreateDbContextAsync();

            List<Counter> counters = new();

            for (int i = 1; i <= 6; i++)
            {
                string counterName = $"Counter {i}";

                var counter = await db.Counters
                    .SingleOrDefaultAsync(
                        c => c.CounterName == counterName);

                if (counter == null)
                {
                    counter = new Counter
                    {
                        CounterName = counterName,
                        QrToken = GenerateToken(),
                        IsActive = true
                    };

                    db.Counters.Add(counter);
                }
                else if (string.IsNullOrWhiteSpace(counter.QrToken))
                {
                    counter.QrToken = GenerateToken();
                }

                counters.Add(counter);
            }

            await db.SaveChangesAsync();

            // Generate QR images using the saved tokens
            List<CounterQrViewModel> result = new();

            foreach (var counter in counters)
            {
                string url =
                    $"{baseUrl.TrimEnd('/')}/table/{Uri.EscapeDataString(counter.QrToken)}";

                using var qrData = QRCodeGenerator.GenerateQrCode(
                    url,
                    QRCodeGenerator.ECCLevel.Q
                );

                var png = new PngByteQRCode(qrData);

                byte[] qrImage = png.GetGraphic(20);

                result.Add(new CounterQrViewModel
                {
                    CounterId = counter.CounterId,
                    CounterName = counter.CounterName,
                    Url = url,
                    QrCodeBase64 = Convert.ToBase64String(qrImage)
                });
            }

            return result;
        }
    }

    public class CounterQrViewModel
    {
        public int CounterId { get; set; }

        public string CounterName { get; set; } = "";

        public string Url { get; set; } = "";

        public string QrCodeBase64 { get; set; } = "";

        public string ImageDataUri =>
            $"data:image/png;base64,{QrCodeBase64}";

        public string DownloadFileName =>
            $"{CounterName.Replace(" ", "-")}-QR.png";
    }
}
