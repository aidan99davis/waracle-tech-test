using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json.Serialization;

namespace Repository.Models
{
    public class RoomBooking : DomainObject, IEntityTypeConfiguration<RoomBooking>
    {
        public Guid BookingId { get; set; }
        [JsonIgnore]
        public Booking Booking { get; set; } = null!;

        public Guid RoomId { get; set; }
        [JsonIgnore]
        public Room Room { get; set; } = null!;

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public void Configure(EntityTypeBuilder<RoomBooking> b)
        {
            b.HasKey(x => new { x.BookingId, x.RoomId }); // composite PK

            b.HasOne(x => x.Booking)
             .WithMany(x => x.BookingRooms)
             .HasForeignKey(x => x.BookingId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Room)
             .WithMany(x => x.BookingRooms)
             .HasForeignKey(x => x.RoomId)
             .OnDelete(DeleteBehavior.Restrict); // keep history if room remains
        }
    }
}
