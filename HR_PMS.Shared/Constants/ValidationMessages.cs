using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Constants
{
    public static class ValidationMessages
    {
        public const string UsernameLength = "Username must be between 3 and 50 characters.";
        public const string InvalidEmail = "Invalid email format.";
        public const string PasswordMinLength = "Password must be at least 8 characters long.";
        public const string PasswordUppercase = "Password must contain at least one uppercase letter.";
        public const string PasswordNumber = "Password must contain at least one number.";
        public const string AgeLimit = "You must be at least 13 years old.";
        public const string PasswordRequired = "Password is required";
        public const string CurrentPasswordRequired = "Current Password is required";
        public const string ConfirmPasswordRequired = "Confirm Password is required";
        public const string PasswordMismatch = "Passwords do not match.";
        public const string EmailRequired = "Email is required";
        public const string ConfirmEmailRequired = "Confirm email is required";
        public const string EmailMismatch = "Emails do not match.";
        public const string OtpRequired = "OTP is required.";
        public const string OtpInvalid = "OTP must be exactly 6 digits.";
        public const string OtpNumeric = "OTP must contain only numbers.";
    }
}
