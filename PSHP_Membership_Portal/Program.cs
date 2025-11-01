using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.Payment;
using PSHP_Membership_Portal.Models.Payment.Payment;
using PSHP_Membership_Portal.Repository;
using PSHP_Membership_Portal.Services;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection.Emit;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set your timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Add background service
builder.Services.AddHostedService<ReminderBackgroundService>();
// Add notification services
builder.Services.AddScoped<NotificationService>();
// Add services to the container.
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
// Add PayPro service
builder.Services.Configure<PayProSettings>(builder.Configuration.GetSection("PayProSettings"));
System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

// Add payment history service
builder.Services.AddScoped<IPaymentHistoryRepository, PaymentHistoryRepository>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IPayProService, PayProService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddHttpClient("PayPro", client =>
{
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy =>
        policy.RequireRole("Admin"));
});
builder.Services.AddScoped<IPayProService, PayProService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Membership}/{action=Register}/{id?}");

app.Run();
