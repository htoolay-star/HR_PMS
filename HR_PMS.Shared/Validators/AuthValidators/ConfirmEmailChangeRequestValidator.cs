using FluentValidation;
using HR_PMS.Shared.DTOs.AuthDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Validators.AuthValidators
{
    public class ConfirmEmailChangeRequestValidator : AbstractValidator<ConfirmEmailChangeRequest>
    {
        public ConfirmEmailChangeRequestValidator()
        {
            RuleFor(x => x.Otp).OtpRules();
        }
    }
}
