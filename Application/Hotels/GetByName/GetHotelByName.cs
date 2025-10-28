using MediatR;

namespace Application.Hotels.GetByName
{
    public class GetHotelByName : IRequest<HotelDto>
    {
        public string Name { get; set; }
    }
}
