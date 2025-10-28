using Application.Rooms;
using AutoMapper;
using Repository.Models;

namespace Application.Bookings
{
    [Serializable]
    public class BookingDto
    {
        public string BookingReference { get; set; }
        public string HotelName { get; set; }
        public IList<RoomDto> Rooms { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
    }

    public class BookingDtoProfile : Profile 
    {
        public BookingDtoProfile()
        {
            CreateMap<Booking, BookingDto>()
                .ForMember(dest => dest.HotelName, opt => opt.MapFrom(src => src.Hotel.Name))
                .ForMember(dest => dest.BookingReference, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Rooms, opt => opt.MapFrom(src => src.BookingRooms.Select(br => br.Room)));
        }
    }
}
