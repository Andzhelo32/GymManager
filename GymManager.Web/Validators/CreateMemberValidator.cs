using FluentValidation;
using GymManager.Web.DTOs;

namespace GymManager.Web.Validators
{
    public class CreateMemberValidator : AbstractValidator<CreateMemberRequest>
    {
        public CreateMemberValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .Length(2, 50);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress().WithMessage("A valid email is required.");
        }
    }
}
