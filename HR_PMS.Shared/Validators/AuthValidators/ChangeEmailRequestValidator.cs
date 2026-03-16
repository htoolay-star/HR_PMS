using FluentValidation;
using HR_PMS.Shared.Constants;
using HR_PMS.Shared.DTOs.AuthDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Validators.AuthValidators
{
    public class ChangeEmailRequestValidator : AbstractValidator<ChangeEmailRequest>
    {
        public ChangeEmailRequestValidator()
        {
            RuleFor(x => x.NewEmail)
                .EmailRules();

            RuleFor(x => x.ConfirmEmail)
                .ConfirmEmailRules(x => x.NewEmail);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(ValidationMessages.PasswordRequired);
        }
    }
}
