using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json.Serialization;

namespace Repository.Models
{
    public class Room : DomainObject, IEntityTypeConfiguration<Room>
    {
        public Guid HotelId { get; set; }
        [JsonIgnore]
        public Hotel Hotel { get; set; } = null!;
        public string Identifier { get; set; } = string.Empty; // string instead of number to allow floor based numbering systems like floor 0 room 1 = room 01.
        public RoomType TypeRoom { get; set; }
        public ICollection<RoomBooking> BookingRooms { get; set; } = new List<RoomBooking>();

        public void Configure(EntityTypeBuilder<Room> b)
        {
            b.HasKey(x => x.Id);

            b.Property(x => x.Identifier)
             .IsRequired()
             .HasMaxLength(20);

            b.HasIndex(x => new { x.HotelId, x.TypeRoom });

            b.HasOne(x => x.Hotel)
             .WithMany(x => x.Rooms)
             .HasForeignKey(x => x.HotelId)
             .OnDelete(DeleteBehavior.Cascade);
        }

        public enum RoomType 
        { 
            Single = 1,
            Double = 2,
            Deluxe = 4
        }
    }
}
