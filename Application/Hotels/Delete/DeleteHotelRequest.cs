using MediatR;

namespace Application.Hotels.Delete
{
    public class DeleteHotelRequest : IRequest
    {
        public Guid Id { get; set; }
    }
}
