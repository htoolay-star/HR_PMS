using FluentValidation;
using HR_PMS.Shared.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Validators
{
    public static class ValidationExtensions
    {
        public static IRuleBuilderOptions<T, string?> UsernameRules<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Length(3, 50).WithMessage(ValidationMessages.UsernameLength);

        public static IRuleBuilderOptions<T, string?> EmailRules<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.EmailAddress().WithMessage(ValidationMessages.InvalidEmail);

        public static IRuleBuilderOptions<T, string?> PasswordRules<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.MinimumLength(8).WithMessage(ValidationMessages.PasswordMinLength)
                       .Matches(@"[A-Z]").WithMessage(ValidationMessages.PasswordUppercase)
                       .Matches(@"[0-9]").WithMessage(ValidationMessages.PasswordNumber);

        public static IRuleBuilderOptions<T, DateOnly?> AgeRules<T>(this IRuleBuilder<T, DateOnly?> ruleBuilder)
        {
            return ruleBuilder.Must(date =>
            {
                if (date == null) return true;

                var today = DateOnly.FromDateTime(DateTime.Now);
                return date <= today.AddYears(-13);
            })
            .WithMessage(ValidationMessages.AgeLimit);
        }

        public static IRuleBuilderOptions<T, string?> ConfirmPasswordRules<T>(
            this IRuleBuilder<T, string?> ruleBuilder,
            System.Linq.Expressions.Expression<Func<T, string?>> comparisonProperty)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(ValidationMessages.ConfirmPasswordRequired)
                .Equal(comparisonProperty).WithMessage(ValidationMessages.PasswordMismatch);
        }

        public static IRuleBuilderOptions<T, string?> ConfirmEmailRules<T>(
            this IRuleBuilder<T, string?> ruleBuilder,
            System.Linq.Expressions.Expression<Func<T, string?>> comparisonProperty)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(ValidationMessages.ConfirmEmailRequired)
                .Equal(comparisonProperty).WithMessage(ValidationMessages.EmailMismatch);
        }

        public static IRuleBuilderOptions<T, string?> OtpRules<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.NotEmpty().WithMessage(ValidationMessages.OtpRequired)
               .Length(6).WithMessage(ValidationMessages.OtpInvalid)
               .Must(otp => string.IsNullOrEmpty(otp) || otp.All(char.IsDigit))
               .WithMessage(ValidationMessages.OtpNumeric);
    }
}
