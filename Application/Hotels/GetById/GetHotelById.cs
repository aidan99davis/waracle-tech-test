using MediatR;

namespace Application.Hotels.GetById
{
    public class GetHotelById : IRequest<HotelDto>
    {
        public Guid Id { get; set; }
    }
}
