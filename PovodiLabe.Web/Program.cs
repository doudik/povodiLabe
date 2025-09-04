var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.Configure<PovodiLabe.Web.Services.WaterSourceOptions>(builder.Configuration.GetSection("WaterSource"));

// HttpClient for data providers
builder.Services.AddHttpClient();

// Register underlying providers
builder.Services.AddSingleton<PovodiLabe.Web.Services.ChmiWaterLevelProvider>();
builder.Services.AddSingleton<PovodiLabe.Web.Services.ChmiHtmlScraperProvider>();
builder.Services.AddSingleton<PovodiLabe.Web.Services.MockWaterLevelProvider>();

// In development, use mock provider to guarantee visible demo data
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<PovodiLabe.Web.Services.IWaterLevelProvider>(sp =>
        sp.GetRequiredService<PovodiLabe.Web.Services.MockWaterLevelProvider>());
}
else
{
    // In production, compose with fallback provider to always return some data if possible
    builder.Services.AddSingleton<PovodiLabe.Web.Services.IWaterLevelProvider>(sp =>
    {
        var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<PovodiLabe.Web.Services.WaterSourceOptions>>();
        var chmi = sp.GetRequiredService<PovodiLabe.Web.Services.ChmiWaterLevelProvider>();
        var html = sp.GetRequiredService<PovodiLabe.Web.Services.ChmiHtmlScraperProvider>();
        var mock = sp.GetRequiredService<PovodiLabe.Web.Services.MockWaterLevelProvider>();
        var providers = new List<PovodiLabe.Web.Services.IWaterLevelProvider>();
        if (!string.IsNullOrWhiteSpace(opts.Value.Chmi?.StationsJsonUrl))
        {
            providers.Add(chmi);
        }
        providers.Add(html);
        providers.Add(mock);
        var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<PovodiLabe.Web.Services.FallbackWaterLevelProvider>>();
        return new PovodiLabe.Web.Services.FallbackWaterLevelProvider(providers, logger);
    });
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Stations}/{action=Index}/{id?}");

app.Run();
