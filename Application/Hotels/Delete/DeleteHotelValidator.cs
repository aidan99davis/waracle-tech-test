using FluentValidation;

namespace Application.Hotels.Delete
{
    public class DeleteHotelValidator : AbstractValidator<DeleteHotelRequest>
    {
        public DeleteHotelValidator()
        {
            RuleFor(hotel => hotel.Id).NotNull().NotEmpty();
        }
    }
}
