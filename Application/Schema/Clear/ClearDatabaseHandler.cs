using MediatR;
using Repository;

namespace Application.Schema.Clear
{
    public class ClearDatabaseHandler : IRequestHandler<ClearDatabase>
    {
        private readonly DatabaseContext _databaseContext;
        public ClearDatabaseHandler(DatabaseContext context) 
        {
            _databaseContext = context;
        }

        public async Task Handle(ClearDatabase request, CancellationToken cancellationToken)
        {
            _databaseContext.Hotels.RemoveRange(_databaseContext.Hotels);
            _databaseContext.Rooms.RemoveRange(_databaseContext.Rooms);
            _databaseContext.Bookings.RemoveRange(_databaseContext.Bookings);
            _databaseContext.RoomBookings.RemoveRange(_databaseContext.RoomBookings);

            await _databaseContext.SaveChangesAsync();

        }
    }
}
