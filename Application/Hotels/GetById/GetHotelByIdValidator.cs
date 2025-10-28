using FluentValidation;

namespace Application.Hotels.GetById
{
    public class GetHotelByIdValidator : AbstractValidator<GetHotelById>
    {
        public GetHotelByIdValidator()
        {
            RuleFor(request => request.Id).NotNull();
        }
    }
}
