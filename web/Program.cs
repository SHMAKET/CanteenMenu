using Core.Services;
using Core.Interfaces;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var culture = new CultureInfo("ru-RU");
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Data.DatabaseContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(culture);
    options.SupportedCultures = [culture];
    options.SupportedUICultures = [culture];
});

// Add services to the container.
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestHeadersTotalSize = 65536;  // 64KB for all headers
    serverOptions.Limits.MaxRequestHeaderCount = 100;         // max headers
    serverOptions.Limits.MaxRequestLineSize = 16384;          // 16KB for request line
    serverOptions.Limits.MaxRequestBodySize = 52428800;       // 50MB for body
    serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
    serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddRazorPages();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IExcelDishesParser, ExcelDishesParser>();
builder.Services.AddScoped<IMenuImportService, MenuImportService>();
builder.Services.AddScoped<IDishesService, DishesService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderExcelExportService, OrderExcelExportService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRequestLocalization();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
app.Run();