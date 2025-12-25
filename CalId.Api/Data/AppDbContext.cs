using CalId.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CalId.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<MeetingType> MeetingTypes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<CalendarSync> CalendarSyncs { get; set; }
        public DbSet<Notification> Notifications { get; set; }


    }
}
