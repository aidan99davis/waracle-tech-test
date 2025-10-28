using Application.Hotels;
using Application.Rooms;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Models;

namespace Application.Bookings.GetAvailableRooms
{
    public class GetAvailableRoomsHandler : IRequestHandler<GetAvailableRooms, BookingOptionsDto>
    {
        private readonly DatabaseContext _databaseContext;

        public GetAvailableRoomsHandler(
            DatabaseContext context)
        {
            _databaseContext = context;
        }


        public async Task<BookingOptionsDto> Handle(GetAvailableRooms request, CancellationToken cancellationToken)
        {
            var desiredCheckIn = request.CheckIn.Date;
            var desiredCheckOut = desiredCheckIn.AddDays(request.StayDurationNights);

            var (neededDeluxe, neededDouble, neededSingle) = QueryUtils.DetermineRoomsRequired(request.Guests);

            var hotels = await _databaseContext.Hotels.AsNoTracking()
                .Include(h => h.Rooms.Where(r => !r.BookingRooms.Any(br => !(br.Booking.CheckOut <= desiredCheckIn || desiredCheckOut <= br.Booking.CheckIn))))
                .Where(h =>
                    h.Rooms.Count(r =>
                        r.TypeRoom == Room.RoomType.Deluxe &&
                        !r.BookingRooms.Any(br => br.Booking.CheckOut >= desiredCheckIn
                                              || desiredCheckOut >= br.Booking.CheckIn)
                    ) >= neededDeluxe
                    &&
                    h.Rooms.Count(r =>
                        r.TypeRoom == Room.RoomType.Double &&
                        !r.BookingRooms.Any(br => br.Booking.CheckOut >= desiredCheckIn
                                              || desiredCheckOut >= br.Booking.CheckIn)
                    ) >= neededDouble
                    &&
                    h.Rooms.Count(r =>
                        r.TypeRoom == Room.RoomType.Single &&
                        !r.BookingRooms.Any(br => br.Booking.CheckOut >= desiredCheckIn
                                              || desiredCheckOut >= br.Booking.CheckIn)
                    ) >= neededSingle
                )
                .ToListAsync();

                var hotelOptions = hotels
                .Select(h => new HotelWithRoomsDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Rooms =
                        h.Rooms
                         .Where(r => r.TypeRoom == Room.RoomType.Deluxe)
                         .OrderBy(r => r.Identifier)
                         .Select(r => new RoomDto { Identifier = r.Identifier, TypeRoom = r.TypeRoom })
                         .Take(neededDeluxe)
                        .Concat(
                            h.Rooms
                             .Where(r => r.TypeRoom == Room.RoomType.Double)
                             .OrderBy(r => r.Identifier)
                             .Select(r => new RoomDto { Identifier = r.Identifier, TypeRoom = r.TypeRoom })
                             .Take(neededDouble)
                        )
                        .Concat(
                            h.Rooms
                             .Where(r => r.TypeRoom == Room.RoomType.Single)
                             .OrderBy(r => r.Identifier)
                             .Select(r => new RoomDto { Identifier = r.Identifier, TypeRoom = r.TypeRoom })
                             .Take(neededSingle)
                        )
                        .ToList()
                });
            var toReturn = new BookingOptionsDto
            {
                CheckIn = desiredCheckIn,
                CheckOut = desiredCheckOut,
                HotelOptions = hotelOptions.ToList()
            };
            return toReturn;
        }
    }
}
