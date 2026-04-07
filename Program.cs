using BusSeatBooking.Data;
using BusSeatBooking.Models;
using BusSeatBooking.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BusBookingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<SmsSettings>(builder.Configuration.GetSection("SmsSettings"));
builder.Services.AddScoped<INotificationService, NotificationService>();

var app = builder.Build();

// Apply pending migrations and seed routes
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BusBookingContext>();
    db.Database.Migrate();

    if (!db.BusSchedules.Any())
    {
        var today = DateTime.Today;
        var seats = "1A,1B,1C,1D,2A,2B,2C,2D,3A,3B,3C,3D,4A,4B,4C,4D,5A,5B,5C,5D,6A,6B,6C,6D,7A,7B,7C,7D,8A,8B,8C,8D";

        var routes = new[]
        {
            ("Colombo → Kandy",        today.AddDays(1), "Standard2x2"),
            ("Colombo → Galle",        today.AddDays(1), "Standard2x2"),
            ("Colombo → Jaffna",       today.AddDays(2), "Luxury2x1"),
            ("Colombo → Negombo",      today.AddDays(1), "Minibus2x1"),
            ("Kandy → Nuwara Eliya",   today.AddDays(2), "Standard2x2"),
            ("Galle → Matara",         today.AddDays(1), "Minibus2x1"),
            ("Colombo → Anuradhapura", today.AddDays(3), "Luxury2x1"),
            ("Colombo → Trincomalee",  today.AddDays(3), "Sleeper1x1"),
            ("Kandy → Colombo",        today.AddDays(2), "Standard2x2"),
            ("Jaffna → Colombo",       today.AddDays(4), "Luxury2x1"),
        };

        foreach (var (route, date, layout) in routes)
            db.BusSchedules.Add(new BusSchedule { Route = route, TravelDate = date, AvailableSeats = seats, BusLayout = layout });

        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
