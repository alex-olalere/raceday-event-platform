using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Filters;
using RaceDay.Mvc.Services;




// References
// https://learn.microsoft.com/en-us/aspnet/core/mvc/overview
// https://learn.microsoft.com/en-us/aspnet/core/fundamentals/app-state#session-state
// https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory
// https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/areas

var builder = WebApplication.CreateBuilder(args);

// Same culture locally and inside Docker so numbers (21.1 km) and dates are parsed identically
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.Filters.Add<SessionExpiredExceptionFilter>();
});

// Session management - keeps the user's JWT, id, name and role between requests
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".RaceDay.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.IdleTimeout = TimeSpan.FromHours(2); 
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<IRaceDayApiClient, RaceDayApiClient>(client =>
{
    var baseUrl = builder.Configuration["RaceDayApi:BaseUrl"] ?? "http://localhost:5041/";

    if (!baseUrl.EndsWith('/'))
    {
        baseUrl += "/";
    }

    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue("RaceDayApi:TimeoutSeconds", 30));
});

var app = builder.Build();

app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Role-specific areas: /Organiser/... and /Participant/...
app.MapAreaControllerRoute(
    name: "organiser",
    areaName: "Organiser",
    pattern: "Organiser/{controller=Dashboard}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "participant",
    areaName: "Participant",
    pattern: "Participant/{controller=Events}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
