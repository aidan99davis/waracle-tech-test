using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Application.Hotels.GetAll
{
    public class GetHotelsHandler : IRequestHandler<GetHotels, IList<HotelDto>>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly IMapper _mapper;

        public GetHotelsHandler(
            DatabaseContext context,
            IMapper mapper)
        { 
            _databaseContext = context;
            _mapper = mapper;
        }


        public async Task<IList<HotelDto>> Handle(GetHotels request, CancellationToken cancellationToken)
        {
            var hotels = await _databaseContext.Hotels.AsNoTracking().ToListAsync();

            return _mapper.Map<IList<HotelDto>>(hotels);
        }
    }
}
