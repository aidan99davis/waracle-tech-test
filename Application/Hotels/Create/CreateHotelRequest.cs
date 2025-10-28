using MediatR;

namespace Application.Hotels.Create
{
    public class CreateHotelRequest : IRequest<HotelDto>
    {
        public string Name { get; set; }
        public int SingleRooms { get; set; }
        public int DoubleRooms { get; set; }
        public int DeluxeRooms { get; set; }
    }
}
