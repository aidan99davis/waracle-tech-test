using Microsoft.EntityFrameworkCore;
using Repository.Models;

namespace Repository
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<RoomBooking> RoomBookings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=host.docker.internal;Port=3306;Database=ef;User Id=app;Password=app_pw;SslMode=None;AllowPublicKeyRetrieval=True;";
            var serverVersion = new MySqlServerVersion(new Version(8, 4, 0));
            optionsBuilder.UseMySql(connectionString, serverVersion,
                                mySqlOptions => mySqlOptions.EnableRetryOnFailure());
        }
    }
}
