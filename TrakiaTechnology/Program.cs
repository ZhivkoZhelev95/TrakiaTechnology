using TrakiaTechnology.Services;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Localization;
using System.Threading.RateLimiting;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Localization.
builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

// MVC and view localization.
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// Email service.
builder.Services.AddHttpClient<IEmailService, EmailService>();

// Contact form rate limiting.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("ContactForm", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.OnRejected = async (context, cancellationToken) =>
    {
        bool isBulgarian = CultureInfo.CurrentUICulture
            .TwoLetterISOLanguageName == "bg";

        context.HttpContext.Response.ContentType =
            "text/plain; charset=utf-8";

        string message = isBulgarian
            ? "Твърде много заявки. Моля, изчакайте една минута и опитайте отново."
            : "Too many requests. Please wait one minute and try again.";

        await context.HttpContext.Response.WriteAsync(
            message,
            cancellationToken);
    };
});

var app = builder.Build();

// Supported website languages.
var supportedCultures = new[]
{
    new CultureInfo("bg-BG"),
    new CultureInfo("en-US")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("bg-BG"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

// Use the selected language cookie.
localizationOptions.RequestCultureProviders.Clear();

localizationOptions.RequestCultureProviders.Add(
    new CookieRequestCultureProvider());

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();