using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<FashionApp.Frontend.Repositories.IAuthRepository, FashionApp.Frontend.Repositories.AuthRepository>(client =>
{
    var backendUrl = builder.Configuration["BackendApiUrl"] ?? "http://localhost:5000";
    client.BaseAddress = new Uri(backendUrl);
});
builder.Services.AddHttpClient<FashionApp.Frontend.Repositories.IAdminRepository, FashionApp.Frontend.Repositories.AdminRepository>(client =>
{
    var backendUrl = builder.Configuration["BackendApiUrl"] ?? "http://localhost:5000";
    client.BaseAddress = new Uri(backendUrl);
});
builder.Services.AddHttpClient<FashionApp.Frontend.Repositories.IWebRepository, FashionApp.Frontend.Repositories.WebRepository>(client =>
{
    var backendUrl = builder.Configuration["BackendApiUrl"] ?? "http://localhost:5000";
    client.BaseAddress = new Uri(backendUrl);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.Cookie.Name = "FashionApp_AuthCookie";
    });

// Add Distributed Cache and Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<FashionApp.Frontend.Services.ICartService, FashionApp.Frontend.Services.CartService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Enable Session middleware

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
