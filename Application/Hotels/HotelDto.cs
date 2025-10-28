using AutoMapper;
using Repository.Models;

namespace Application.Hotels
{
    [Serializable]
    public class HotelDto
    {
        public string Name { get; set; }
        public int SingleRooms { get; set; }
        public int DoubleRooms { get; set; }
        public int DeluxeRooms { get; set; }
    }

    public class HotelDtoProfile : Profile 
    {
        public HotelDtoProfile()
        {
            CreateMap<Hotel, HotelDto>();
        }
    }
}
