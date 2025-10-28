using Application.Hotels;
using AutoMapper;
using Repository.Models;
using System.Text.Json.Serialization;

namespace Application.Bookings
{
    [Serializable]
    public class BookingOptionsDto
    {
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public IList<HotelWithRoomsDto> HotelOptions { get; set; }
    }

    public class BookingOptionsDtoProfile : Profile
    {
        public BookingOptionsDtoProfile()
        {
            CreateMap<Booking, BookingOptionsDto>();
        }
    }
}
