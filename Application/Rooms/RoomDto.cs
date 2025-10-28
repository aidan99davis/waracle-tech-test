using AutoMapper;
using Repository.Models;

namespace Application.Rooms
{
    [Serializable]
    public class RoomDto
    {
        public string Identifier { get; set; }
        public Room.RoomType TypeRoom { get; set; }
    }

    public class RoomDtoProfile : Profile
    {
        public RoomDtoProfile()
        {
            CreateMap<Room, RoomDto>();
        }
    }
}
