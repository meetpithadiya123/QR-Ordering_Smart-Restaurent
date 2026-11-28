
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

        // Generate six QR codes.
        // Existing counters and tokens are retained.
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

        // READ EXISTING SIX QR CODES FOR PDF GENERATION.
        // This method does not create or update database records.
        public async Task<List<CounterQrViewModel>> GetExistingSixQrCodesAsync(
            string baseUrl)
        {
            await using var db =
                await _contextFactory.CreateDbContextAsync();

            var expectedNames = Enumerable.Range(1, 6)
                .Select(i => $"Counter {i}")
                .ToList();

            var counters = await db.Counters
                .AsNoTracking()
                .Where(c => expectedNames.Contains(c.CounterName))
                .ToListAsync();

            List<CounterQrViewModel> result = new();

            foreach (var name in expectedNames)
            {
                var matchingCounters = counters
                    .Where(c => c.CounterName == name)
                    .ToList();

                if (matchingCounters.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"{name} was not found in the database.");
                }

                if (matchingCounters.Count > 1)
                {
                    throw new InvalidOperationException(
                        $"Multiple records were found for {name}.");
                }

                var counter = matchingCounters[0];

                if (string.IsNullOrWhiteSpace(counter.QrToken))
                {
                    throw new InvalidOperationException(
                        $"{name} does not have a QR token.");
                }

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

    // QR CODE VIEW MODEL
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
