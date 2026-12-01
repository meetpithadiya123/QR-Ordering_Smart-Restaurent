using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using Smart_restaurant.Data;
using Smart_restaurant.Services;
using Smart_restaurent.Components;

var builder = WebApplication.CreateBuilder(args);

// QuestPDF community license
QuestPDF.Settings.License = LicenseType.Community;

// Database connection
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Register application services
builder.Services.AddScoped<Smart_restaurant.Services.CustomerSession>();
builder.Services.AddScoped<Smart_restaurant.Services.CounterQrService>();
builder.Services.AddScoped<Smart_restaurant.Services.CounterService>();
builder.Services.AddScoped<Smart_restaurant.Services.CounterAvailabilityService>();
builder.Services.AddScoped<Smart_restaurant.Services.QrPdfService>();

builder.Services.AddScoped<Smart_restaurant.Services.CustomerService>();
builder.Services.AddScoped<Smart_restaurant.Services.MenuService>();
builder.Services.AddScoped<Smart_restaurant.Services.OrderService>();

builder.Services.AddScoped<Smart_restaurant.Services.OrderTrackingService>();
builder.Services.AddScoped<Smart_restaurant.Services.WaiterCallService>();
builder.Services.AddScoped<Smart_restaurant.Services.KitchenOrderService>();
builder.Services.AddScoped<Smart_restaurant.Services.WaiterDashboardService>();
builder.Services.AddScoped<Smart_restaurant.Services.OwnerDashboardService>();
builder.Services.AddScoped<Smart_restaurant.Services.OwnerReportService>();
builder.Services.AddScoped<Smart_restaurant.Services.OwnerMenuService>();
builder.Services.AddScoped<Smart_restaurant.Services.OwnerAuthService>();
builder.Services.AddScoped<Smart_restaurant.Services.OwnerSession>();

// Blazor Interactive Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true
);

app.UseAntiforgery();

// QR Code PDF download endpoint
app.MapGet("/download-qr-pdf", async (
    HttpContext context,
    Smart_restaurant.Services.CounterQrService qrService,
    Smart_restaurant.Services.QrPdfService pdfService) =>
{
    string baseUrl =
        $"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}";

    try
    {
        // Get the existing six QR codes without generating new tokens
        var qrCodes = await qrService.GetExistingSixQrCodesAsync(baseUrl);

        // Generate PDF
        byte[] pdfBytes = pdfService.GeneratePdf(qrCodes);

        // Download PDF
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

// Static files
app.MapStaticAssets();

// Blazor components and Interactive Server rendering
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Ensure default owner account exists in SQL Server
using (var scope = app.Services.CreateScope())
{
    var ownerAuth = scope.ServiceProvider
        .GetRequiredService<Smart_restaurant.Services.OwnerAuthService>();
    await ownerAuth.EnsureDefaultOwnerAsync();
}

app.Run();