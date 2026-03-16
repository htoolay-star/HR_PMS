using FluentValidation;
using HR_PMS.Shared.Constants;
using HR_PMS.Shared.DTOs.AuthDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Validators.AuthValidators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(ValidationMessages.EmailRequired)
                .EmailRules();

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(ValidationMessages.PasswordRequired);
        }
    }
}
