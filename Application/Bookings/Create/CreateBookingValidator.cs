using FluentValidation;

namespace Application.Bookings.Create
{
    public class CreateBookingValidator : AbstractValidator<CreateBooking>
    {
        public CreateBookingValidator()
        {
            RuleFor(request => request.Hotel).NotNull().NotEmpty();
            RuleFor(request => request.Guests).GreaterThan(0)
                .NotEmpty()
                .WithMessage("Atleast one guest is required.");
            RuleFor(request => request.Guests).LessThan(25)
                .NotEmpty()
                .WithMessage("No hotels available can hold more than 24 guests on any given day.");

            RuleFor(request => request.StayDurationNights).GreaterThan(0)
                .NotEmpty()
                .WithMessage("Atleast one nights stay is required.");

            RuleFor(request => request.CheckIn)
                .GreaterThan(DateTime.UtcNow)
            .WithMessage(x => $"A booking cannot be in the past.");

            RuleFor(request => request.CheckInName).NotNull().NotEmpty();
        }
    }
}
