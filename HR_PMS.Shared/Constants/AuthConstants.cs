using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Constants
{
    public static class AuthConstants
    {
        public static class Roles
        {
            public const int EmployeeId = 1;
            public const int AdminRoleId = 2;

            public const string Employee = "Employee";
            public const string Admin = "Admin";
        }

        public static class Security
        {
            public const int OtpExpiryMinutes = 15;
            public const int RefreshTokenBytes = 64;
            public const int AccessTokenExpiryMinutes = 60;
            public const int RefreshTokenExpiryDays = 7;
        }

        public static class Files
        {
            public static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png" };
            public const string ProfileUploadFolder = "uploads/profiles";
            public const string VideoUploadFolder = "uploads/videos";
            public const long MaxImageSize = 2 * 1024 * 1024;
        }

        public static class CacheKeys
        {
            public const string Registration = "Reg_{0}";
            public const string PasswordReset = "Reset_{0}";
            public const string EmailChange = "EmailChg_{0}";
            public const string RefreshToken = "RT_{0}";

            public const int OtpExpirationMinutes = 15;
        }
    }
}
