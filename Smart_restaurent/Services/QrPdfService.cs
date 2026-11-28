using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Smart_restaurant.Services
{
    public class QrPdfService
    {
        public byte[] GeneratePdf(
            IReadOnlyList<CounterQrViewModel> qrCodes)
        {
            if (qrCodes.Count != 6)
            {
                throw new InvalidOperationException(
                    "Exactly six QR codes are required.");
            }

            return Document.Create(document =>
            {
                // Create one A4 page for each counter.
                foreach (var item in qrCodes)
                {
                    byte[] qrImage =
                        Convert.FromBase64String(item.QrCodeBase64);

                    // Display Counter 1 as Table 1 on the printable card.
                    string tableName = item.CounterName.Replace(
                        "Counter",
                        "Table",
                        StringComparison.OrdinalIgnoreCase
                    );

                    document.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(35);
                        page.PageColor(Colors.White);

                        page.Content()
                            .Border(1)
                            .BorderColor(Colors.Amber.Darken2)
                            .Background(Colors.Brown.Lighten5)
                            .Padding(35)
                            .Column(column =>
                            {
                                column.Item()
                                    .AlignCenter()
                                    .Text("SMARTDINE")
                                    .FontSize(30)
                                    .SemiBold()
                                    .FontColor(Colors.Grey.Darken4);

                                column.Item()
                                    .PaddingTop(8)
                                    .AlignCenter()
                                    .Text("A BETTER WAY TO DINE")
                                    .FontSize(11)
                                    .FontColor(Colors.Amber.Darken2);

                                column.Item()
                                    .PaddingTop(42)
                                    .AlignCenter()
                                    .Text(tableName.ToUpperInvariant())
                                    .FontSize(28)
                                    .Bold()
                                    .FontColor(Colors.Grey.Darken4);

                                column.Item()
                                    .PaddingTop(25)
                                    .AlignCenter()
                                    .Width(270)
                                    .Height(270)
                                    .Image(qrImage)
                                    .FitArea();

                                column.Item()
                                    .PaddingTop(25)
                                    .AlignCenter()
                                    .Text("SCAN TO BROWSE MENU & ORDER")
                                    .FontSize(17)
                                    .Bold()
                                    .FontColor(Colors.Grey.Darken4);

                                column.Item()
                                    .PaddingTop(10)
                                    .AlignCenter()
                                    .Text("Open your phone camera and scan this QR code")
                                    .FontSize(11)
                                    .FontColor(Colors.Grey.Darken2);

                                column.Item()
                                    .PaddingTop(45)
                                    .AlignCenter()
                                    .Text("SMARTDINE | THANK YOU FOR DINING WITH US")
                                    .FontSize(10)
                                    .FontColor(Colors.Amber.Darken2);
                            });
                    });
                }
            })
            .GeneratePdf();
        }
    }
}