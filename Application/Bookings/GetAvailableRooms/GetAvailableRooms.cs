using Application.Bookings;
using MediatR;

namespace Application.Bookings.GetAvailableRooms
{
    public class GetAvailableRooms : IRequest<BookingOptionsDto>
    {
        public int Guests { get; set; }
        public DateTime CheckIn { get; set; }
        public int StayDurationNights { get; set; }
    }
}
