using MediatR;

namespace Application.Bookings.GetByReference
{
    public class GetBookingByReference : IRequest<BookingDto>
    {
        public Guid BookingReference { get; set; }
    }
}
