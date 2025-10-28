using Application.Rooms;
using AutoMapper;
using Repository.Models;

namespace Application.Hotels
{
    [Serializable]
    public class HotelWithRoomsDto
    {
        public Guid Id { get; set;}
        public string Name { get; set; }
        public IList<RoomDto> Rooms { get; set; }
    }

    public class HotelWithRoomsDtoProfile : Profile 
    {
        public HotelWithRoomsDtoProfile()
        {
            CreateMap<Hotel, HotelWithRoomsDto>()
                .ForMember(dest => dest.Rooms, opt => opt.MapFrom(src => src.Rooms));
        }
    }
}
