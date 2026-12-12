using HotelReservation.Core.Interfaces;
using HotelReservation.Data.Database;
using HotelReservation.Data.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
await DatabaseConnection.InitializeAsync(builder.Configuration.GetConnectionString("DefaultConnection"));
SeedData.InitialiserAdministrateurs();
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication("ClientCookie").AddCookie("ClientCookie", options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
}).AddCookie("AdminCookie", options =>
{
    options.LoginPath = "/AdminAuth/Login";
    options.AccessDeniedPath = "/AdminAuth/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<ClientAccountService>();
builder.Services.AddScoped<AdminAccountService>();
builder.Services.AddScoped<ClientRoomService>();
builder.Services.AddScoped<ClientReservationService>();
builder.Services.AddScoped<ClientPaymentService>();
builder.Services.AddScoped<RoomManagementService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<AlertService>();
builder.Services.AddSingleton<IEmailQueue, EmailQueue>();
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddHostedService<EmailBackgroundService>();

WebApplication app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
