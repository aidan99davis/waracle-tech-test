using Application.Exceptions;
using Application.Hotels.Delete;
using MediatR;
using Repository;
using Repository.Models;

namespace Application.Hotels.Create
{
    public class DeleteHotelRequestHandler : IRequestHandler<DeleteHotelRequest>
    {
        private readonly DatabaseContext _databaseContext;

        public DeleteHotelRequestHandler(
            DatabaseContext context) 
        { 
            this._databaseContext = context;
        }

        public async Task Handle(DeleteHotelRequest request, CancellationToken cancellationToken)
        {
            var hotel = await _databaseContext.FindAsync<Hotel>(request.Id) ?? throw new NotFoundException();
            _databaseContext.Hotels.Remove(hotel);
            await _databaseContext.SaveChangesAsync();
        }
    }
}
