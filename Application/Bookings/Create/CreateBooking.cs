using MediatR;

namespace Application.Bookings.Create
{
    public class CreateBooking : IRequest<BookingDto>
    {
        public string Hotel { get; set; }
        public int Guests { get; set; }
        public DateTime CheckIn { get; set; }
        public int StayDurationNights { get; set; }
        public string CheckInName { get; set; }
    }
}
