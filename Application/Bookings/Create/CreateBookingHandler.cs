using Application.Hotels;
using Application.Rooms;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Models;

namespace Application.Bookings.Create
{
    public class CreateBookingHandler : IRequestHandler<CreateBooking, BookingDto>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly IMapper _mapper;

        public CreateBookingHandler(
            DatabaseContext context,
            IMapper mapper)
        {
            _databaseContext = context;
            _mapper = mapper;
        }


        public async Task<BookingDto> Handle(CreateBooking request, CancellationToken cancellationToken)
        {
            var desiredCheckIn = request.CheckIn.Date;
            var desiredCheckOut = desiredCheckIn.AddDays(request.StayDurationNights);

            var (neededDeluxe, neededDouble, neededSingle) = QueryUtils.DetermineRoomsRequired(request.Guests);


            var hotel = await _databaseContext.Hotels.AsNoTracking()
                .Include(h => h.Rooms.Where(r => !r.BookingRooms.Any(br => !(br.Booking.CheckOut <= desiredCheckIn || desiredCheckOut <= br.Booking.CheckIn))))
                .Where(h => h.Name.Equals(request.Hotel))
                .Where(h =>
                    h.Rooms.Count(r =>
                        r.TypeRoom == Room.RoomType.Deluxe &&
                        r.BookingRooms.All(br => br.Booking.CheckOut <= desiredCheckIn
                                              || desiredCheckOut <= br.Booking.CheckIn)
                    ) >= neededDeluxe
                    &&
                    h.Rooms.Count(r =>
                        r.TypeRoom == Room.RoomType.Double &&
                        r.BookingRooms.All(br => br.Booking.CheckOut <= desiredCheckIn
                                              || desiredCheckOut <= br.Booking.CheckIn)
                    ) >= neededDouble
                    &&
                    h.Rooms.Count(r =>
                        r.TypeRoom == Room.RoomType.Single &&
                        r.BookingRooms.All(br => br.Booking.CheckOut <= desiredCheckIn
                                              || desiredCheckOut <= br.Booking.CheckIn)
                    ) >= neededSingle
                )
                .FirstOrDefaultAsync();

            if (hotel is null) throw new Exception($"Hotel {request.Hotel} no longer has available rooms.");

            var hotelRooms = hotel.Rooms
                     .Where(r => r.TypeRoom == Room.RoomType.Deluxe)
                     .OrderBy(r => r.Identifier)
                     .Take(neededDeluxe)
                    .Concat(
                        hotel.Rooms
                         .Where(r => r.TypeRoom == Room.RoomType.Double)
                         .OrderBy(r => r.Identifier)
                         .Take(neededDouble)
                    )
                    .Concat(
                        hotel.Rooms
                         .Where(r => r.TypeRoom == Room.RoomType.Single)
                         .OrderBy(r => r.Identifier)
                         .Take(neededSingle)
                    );

            var roomBookings = new List<RoomBooking>();

            Guid bookingId = Guid.NewGuid();

            foreach(Room room in hotelRooms) 
            {
                roomBookings.Add(new RoomBooking() 
                { 
                    RoomId = room.Id,
                    BookingId = bookingId,
                    CheckIn = desiredCheckIn,
                    CheckOut = desiredCheckOut,
                });
            }

            var booking = new Booking()
            {
                Id = bookingId,
                CheckIn = desiredCheckIn,
                CheckOut = desiredCheckOut,
                CheckInName = request.CheckInName,
                HotelId = hotel.Id,
                BookingRooms = roomBookings,
            };

            _databaseContext.Add(booking);
            await _databaseContext.SaveChangesAsync();

            return new BookingDto
            {
                BookingReference = bookingId.ToString(),
                CheckIn = desiredCheckIn,
                CheckOut = desiredCheckOut,
                HotelName = hotel.Name,
                Rooms = _mapper.Map<IList<RoomDto>>(hotelRooms)
            };
        }
    }
}
