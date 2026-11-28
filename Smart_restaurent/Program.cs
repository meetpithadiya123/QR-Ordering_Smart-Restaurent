using Smart_restaurent.Components;
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);


builder.Services.AddScoped<Smart_restaurant.Services.CustomerSession>();
builder.Services.AddScoped<Smart_restaurant.Services.CounterQrService>();
builder.Services.AddScoped<Smart_restaurant.Services.CounterService>();
builder.Services.AddScoped<Smart_restaurant.Services.QrPdfService>();
builder.Services.AddScoped<Smart_restaurant.Services.CustomerService>();
builder.Services.AddScoped<Smart_restaurant.Services.MenuService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapGet("/download-qr-pdf", async (
    HttpContext context,
    Smart_restaurant.Services.CounterQrService qrService,
    Smart_restaurant.Services.QrPdfService pdfService) =>
{
    string baseUrl =
        $"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}";

    try
    {
        // Read the existing six QR tokens.
        var qrCodes =
            await qrService.GetExistingSixQrCodesAsync(baseUrl);

        // Generate the six-page PDF.
        byte[] pdfBytes = pdfService.GeneratePdf(qrCodes);

        // Return the PDF as a downloadable file.
        return Results.File(
            pdfBytes,
            "application/pdf",
            "SmartDine-QR-Cards.pdf"
        );
    }
    catch (InvalidOperationException ex)
    {
        return Results.Problem(
            title: "QR codes are not ready",
            detail: ex.Message,
            statusCode: StatusCodes.Status409Conflict
        );
    }
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
