using FluentValidation;

namespace Application.Hotels.Create
{
    public class CreateHotelValidator : AbstractValidator<CreateHotelRequest>
    {
        public CreateHotelValidator()
        {
            RuleFor(hotel => hotel.Name).NotNull().NotEmpty();

            RuleFor(hotel => hotel)
                .Must(hotel => hotel.SingleRooms + hotel.DoubleRooms + hotel.DeluxeRooms >= 1)
            .WithMessage(x => $"A hotel must have at least 1 room.");

            RuleFor(hotel => hotel)
                .Must(hotel => hotel.SingleRooms + hotel.DoubleRooms + hotel.DeluxeRooms <= 6)
            .WithMessage(x => $"A hotel can have at most 6 rooms.");
        }
    }
}
