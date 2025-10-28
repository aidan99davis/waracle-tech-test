using Application.Bookings.GetAvailableRooms;
using Application.Hotels.Create;
using Application.Schema.Clear;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace WaracleTechTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SchemaController : ControllerBase
    {
        private readonly ILogger<SchemaController> _logger;
        private readonly IMediator _mediator;

        public SchemaController(
            ILogger<SchemaController> logger, 
            IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost("Populate")]
        public async Task<IActionResult> Create(CancellationToken cancellation)
        {
            try
            {
                Random random = new Random();
                var names = new string[] { "hotel one", "hotel two", "hotel three", "hotel four", "hotel five", "hotel six" };
                await _mediator.Send(new CreateHotelRequest()
                {
                    Name = names[0],
                    DeluxeRooms = 2,
                    DoubleRooms = 2,
                    SingleRooms = 2
                }, cancellation);
                await _mediator.Send(new CreateHotelRequest()
                {
                    Name = names[1],
                    DeluxeRooms = 6,
                    DoubleRooms = 0,
                    SingleRooms = 0
                }, cancellation);
                await _mediator.Send(new CreateHotelRequest()
                {
                    Name = names[2],
                    DeluxeRooms = 0,
                    DoubleRooms = 6,
                    SingleRooms = 0
                }, cancellation);
                await _mediator.Send(new CreateHotelRequest()
                {
                    Name = names[3],
                    DeluxeRooms = 0,
                    DoubleRooms = 0,
                    SingleRooms = 6
                }, cancellation);
                await _mediator.Send(new CreateHotelRequest()
                {
                    Name = names[4],
                    DeluxeRooms = 1,
                    DoubleRooms = 3,
                    SingleRooms = 2
                }, cancellation);
                await _mediator.Send(new CreateHotelRequest()
                {
                    Name = names[5],
                    DeluxeRooms = 0,
                    DoubleRooms = 3,
                    SingleRooms = 3
                }, cancellation);

                return Ok();
            }
            catch (Exception ex) 
            { 
                return BadRequest(ex);
            }
        }

        [HttpPost("Clear")]
        public async Task<IActionResult> Clear(CancellationToken cancellation)
        {
            try
            {
                await _mediator.Send(new ClearDatabase(), cancellation);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
