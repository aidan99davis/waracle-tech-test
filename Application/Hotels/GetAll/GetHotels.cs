using MediatR;

namespace Application.Hotels.GetAll
{
    public class GetHotels : IRequest<IList<HotelDto>>
    {
    }
}
