using Application.Exceptions;
using Application.Hotels.GetByName;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Application.Hotels.GetById
{
    public class GetHotelByNameHandler : IRequestHandler<GetHotelByName, HotelDto>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly IMapper _mapper;

        public GetHotelByNameHandler(
            DatabaseContext context,
            IMapper mapper)
        { 
            _databaseContext = context;
            _mapper = mapper;
        }


        public async Task<HotelDto> Handle(GetHotelByName request, CancellationToken cancellationToken)
        {
            var hotel = _databaseContext.Hotels.AsNoTracking().FirstOrDefaultAsync(h => h.Name.Equals(request.Name)) ?? throw new NotFoundException();

            return _mapper.Map<HotelDto>(hotel);
        }
    }
}
