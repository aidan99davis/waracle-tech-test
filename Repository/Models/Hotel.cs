using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json.Serialization;

namespace Repository.Models
{
    public class Hotel : DomainObject, IEntityTypeConfiguration<Hotel>
    {
        public string Name { get; set; }
        public int SingleRooms { get; set; }
        public int DoubleRooms { get; set; }
        public int DeluxeRooms { get; set; }
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
        [JsonIgnore]
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public void Configure(EntityTypeBuilder<Hotel> b)
        {
            b.HasKey(x => x.Id);

            b.Property(x => x.Name)
             .IsRequired()
             .HasMaxLength(200);

            b.HasIndex(x => x.Name);

            b.HasMany(x => x.Rooms)
             .WithOne(x => x.Hotel)
             .HasForeignKey(x => x.HotelId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(x => x.Bookings)
             .WithOne(x => x.Hotel)
             .HasForeignKey(x => x.HotelId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
