using Application.Hotels.GetByName;
using FluentValidation;

namespace Application.Hotels.GetById
{
    public class GetHotelByNameValidator : AbstractValidator<GetHotelByName>
    {
        public GetHotelByNameValidator()
        {
            RuleFor(request => request.Name).NotNull().NotEmpty();
        }
    }
}
