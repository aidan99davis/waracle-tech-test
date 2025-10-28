using MediatR;

namespace Application.Rooms.GetAll
{
    public class GetHotelRooms : IRequest<IList<RoomDto>>
    {
        public Guid Id { get; set; }
    }
}
