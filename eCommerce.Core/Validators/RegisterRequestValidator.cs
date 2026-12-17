using eCommerce.Core.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.Validators
{
  public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
  {
    public RegisterRequestValidator()
    {
      RuleFor(temp => temp.Email).NotEmpty().WithMessage("Email must not be empty")
        .EmailAddress().WithMessage("Email must follow a valid email address format.");

      RuleFor(temp => temp.Password).NotEmpty().WithMessage("Password must not be empty");

      RuleFor(temp => temp.PersonName).NotEmpty().WithMessage("Name must not be empty")
        .Length(1,50).WithMessage("Name should be between 1 and 50 characters long");

      RuleFor(temp => temp.Gender).IsInEnum().WithMessage("Gender must be a valid enum value (Male, Female, Others).");

    }
  }
}
