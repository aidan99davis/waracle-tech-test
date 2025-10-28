using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Models;

namespace Application.Hotels.Create
{
    public class CreateHotelRequestHandler : IRequestHandler<CreateHotelRequest, HotelDto>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly IMapper _mapper;

        public CreateHotelRequestHandler(
            DatabaseContext context,
            IMapper mapper) 
        { 
            this._databaseContext = context;
            this._mapper = mapper;
        }

        public async Task<HotelDto> Handle(CreateHotelRequest request, CancellationToken cancellationToken)
        { 
            var existingHotel = await _databaseContext.Hotels.Where(c => c.Name.Equals(request.Name)).FirstOrDefaultAsync();

            if (existingHotel != null) throw new Exception("A hotel with this name already exists.");

            var hotel = new Hotel()
            {
                Name = request.Name,
                SingleRooms = request.SingleRooms,
                DoubleRooms = request.DoubleRooms,
                DeluxeRooms = request.DeluxeRooms,
            };

            // generate rooms.
            for (int i = 0; i < request.SingleRooms; i++) 
            {
                var newRoom = new Room() 
                { 
                    Identifier = "Single-" + i,
                    TypeRoom = Room.RoomType.Single
                };
                hotel.Rooms.Add(newRoom);
            }
            for (int i = 0; i < request.DoubleRooms; i++)
            {
                var newRoom = new Room()
                {
                    Identifier = "Double-" + i,
                    TypeRoom = Room.RoomType.Double
                };
                hotel.Rooms.Add(newRoom);
            }
            for (int i = 0; i < request.DeluxeRooms; i++)
            {
                var newRoom = new Room()
                {
                    Identifier = "Deluxe-" + i,
                    TypeRoom = Room.RoomType.Deluxe
                };
                hotel.Rooms.Add(newRoom);
            }

            await _databaseContext.AddAsync(hotel);
            await _databaseContext.SaveChangesAsync();

            return _mapper.Map<HotelDto>(hotel);
        }
    }
}
