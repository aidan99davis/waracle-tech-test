using Application.Exceptions;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Models;

namespace Application.Bookings.GetByReference
{
    public class GetBookingByReferenceHandler : IRequestHandler<GetBookingByReference, BookingDto>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly IMapper _mapper;

        public GetBookingByReferenceHandler(
            DatabaseContext context,
            IMapper mapper)
        {
            _databaseContext = context;
            _mapper = mapper;
        }

        public async Task<BookingDto> Handle(GetBookingByReference request, CancellationToken cancellationToken)
        {
            var booking = await _databaseContext.Bookings
                .Include(b => b.Hotel)
                .Include(c => c.BookingRooms)
                    .ThenInclude(br => br.Room)
                .Where(b => b.Id.Equals(request.BookingReference))
                .FirstOrDefaultAsync(cancellationToken);
                
            return _mapper.Map<BookingDto>(booking);
        }
    }
}
