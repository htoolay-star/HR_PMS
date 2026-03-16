using FluentValidation;
using HR_PMS.Shared.DTOs.AuthDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Validators.AuthValidators
{
    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(x => x.Username).UsernameRules().When(x => x.Username != null);
            RuleFor(x => x.DateOfBirth).AgeRules().When(x => x.DateOfBirth != null);
            RuleFor(x => x.Gender).InclusiveBetween((byte)1, (byte)3).When(x => x.Gender != null);
        }
    }
}
