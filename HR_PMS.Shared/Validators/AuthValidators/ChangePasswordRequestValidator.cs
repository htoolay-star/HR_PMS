using FluentValidation;
using HR_PMS.Shared.Constants;
using HR_PMS.Shared.DTOs.AuthDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Validators.AuthValidators
{
    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage(ValidationMessages.CurrentPasswordRequired);

            RuleFor(x => x.NewPassword)
                .PasswordRules();

            RuleFor(x => x.ConfirmPassword)
                .ConfirmPasswordRules(x => x.NewPassword);
        }
    }
}
