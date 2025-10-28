using Application.Exceptions;
using AutoMapper;
using MediatR;
using Repository;
using Repository.Models;

namespace Application.Hotels.GetById
{
    public class GetHotelByIdHandler : IRequestHandler<GetHotelById, HotelDto>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly IMapper _mapper;

        public GetHotelByIdHandler(
            DatabaseContext context,
            IMapper mapper)
        { 
            _databaseContext = context;
            _mapper = mapper;
        }


        public async Task<HotelDto> Handle(GetHotelById request, CancellationToken cancellationToken)
        {
            var hotel = await _databaseContext.FindAsync<Hotel>(request.Id) ?? throw new NotFoundException();

            return _mapper.Map<HotelDto>(hotel);
        }
    }
}
