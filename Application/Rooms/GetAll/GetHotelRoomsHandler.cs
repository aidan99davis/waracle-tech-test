using Application.Exceptions;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Application.Rooms.GetAll
{
    public class GetHotelRoomsHandler : IRequestHandler<GetHotelRooms, IList<RoomDto>>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly IMapper _mapper;

        public GetHotelRoomsHandler(
            DatabaseContext context,
            IMapper mapper)
        { 
            _databaseContext = context;
            _mapper = mapper;
        }


        public async Task<IList<RoomDto>> Handle(GetHotelRooms request, CancellationToken cancellationToken)
        {
            var hotel = await _databaseContext.Hotels
                .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.Id.Equals(request.Id)) ?? throw new NotFoundException();

            return _mapper.Map<IList<RoomDto>>(hotel.Rooms);
        }
    }
}
