using FluentValidation;
using HR_PMS.Shared.DTOs.AuthDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Validators.AuthValidators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Username).NotEmpty().UsernameRules();
            RuleFor(x => x.Email).NotEmpty().EmailRules();
            RuleFor(x => x.Password).NotEmpty().PasswordRules();
            RuleFor(x => x.ConfirmPassword).ConfirmPasswordRules(x => x.Password);
            RuleFor(x => x.DateOfBirth).NotEmpty().AgeRules();
        }
    }
}
