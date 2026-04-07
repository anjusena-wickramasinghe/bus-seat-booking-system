using Microsoft.EntityFrameworkCore;
using BusSeatBooking.Models;

namespace BusSeatBooking.Data
{
    public class BusBookingContext : DbContext
    {
        public BusBookingContext(DbContextOptions<BusBookingContext> options)
            : base(options)
        {
        }

        public DbSet<BusSchedule> BusSchedules { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
    }
}
