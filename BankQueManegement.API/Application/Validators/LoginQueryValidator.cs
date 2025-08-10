using Application.Auth.Queries;
using FluentValidation;

namespace Application.Validators
{
    public class LoginQueryValidator : AbstractValidator<LoginQuery>
    {
        public LoginQueryValidator()
        {
            RuleFor(x => x.Request.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Request.Password)
                .NotEmpty().WithMessage("Password is required.");
        }
    }
}
