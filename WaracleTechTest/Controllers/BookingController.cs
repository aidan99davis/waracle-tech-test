using Application.Bookings;
using Application.Bookings.Create;
using Application.Bookings.GetAvailableRooms;
using Application.Bookings.GetByReference;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WaracleTechTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly ILogger<BookingController> _logger;
        private readonly IMediator _mediator;

        public BookingController(
            ILogger<BookingController> logger, 
            IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost("CheckAvailable")]
        public async Task<ActionResult<BookingOptionsDto>> Check([FromBody] GetAvailableRooms getAvailable, CancellationToken cancellation)
        {
            try
            {
                var result = await _mediator.Send(getAvailable, cancellation);
                return Ok(result);
            }
            catch (Exception ex) 
            { 
                return BadRequest(ex);
            }
        }

        [HttpPost("CreateBooking")]
        public async Task<ActionResult<BookingOptionsDto>> Create([FromBody] CreateBooking createBooking, CancellationToken cancellation)
        {
            try
            {
                var result = await _mediator.Send(createBooking, cancellation);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<BookingDto>> GetBookingByreference([FromQuery] GetBookingByReference query, CancellationToken cancellation) 
        {
            try
            {
                var result = await _mediator.Send(query, cancellation);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
