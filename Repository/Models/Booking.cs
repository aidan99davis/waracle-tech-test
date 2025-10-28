using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json.Serialization;

namespace Repository.Models
{
    public class Booking : DomainObject, IEntityTypeConfiguration<Booking>
    {
        public Guid HotelId { get; set; }
        [JsonIgnore]
        public Hotel Hotel { get; set; } = null!;

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public string CheckInName { get; set; }
        public ICollection<RoomBooking> BookingRooms { get; set; } = new List<RoomBooking>();

        public void Configure(EntityTypeBuilder<Booking> b)
        {
            b.HasKey(x => x.Id);

            b.Property(x => x.CheckInName)
             .IsRequired()
             .HasMaxLength(200);

            b.HasOne(x => x.Hotel)
             .WithMany(x => x.Bookings)
             .HasForeignKey(x => x.HotelId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
