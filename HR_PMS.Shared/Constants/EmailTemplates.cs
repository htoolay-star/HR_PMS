using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Constants
{
    public static class EmailTemplates
    {
        private const string CorporateColor = "#2C3E50";

        public const string OtpEmailBody = @"
        <div style='max-width: 500px; margin: 0 auto; font-family: Segoe UI, Tahoma, sans-serif; border: 1px solid #f0f0f0; border-radius: 12px; overflow: hidden;'>
            <div style='background-color: " + CorporateColor + @"; padding: 20px; text-align: center;'>
                <h1 style='color: white; margin: 0;'>HR-PMS</h1>
            </div>
            <div style='padding: 30px; text-align: center;'>
                <h2 style='color: #333;'>Account Verification</h2>
                <p style='color: #666;'>To complete your registration or login, please use the following security code:</p>
                <div style='margin: 30px auto; padding: 15px; background-color: #f9f9f9; border: 2px dashed " + CorporateColor + @"; border-radius: 8px; display: inline-block;'>
                    <span style='font-size: 32px; font-weight: bold; letter-spacing: 8px; color: " + CorporateColor + @";'>{0}</span>
                </div>
                <p style='color: #999; font-size: 13px;'>This code is valid for 15 minutes. For security reasons, do not share this code with anyone.</p>
            </div>
            <div style='background-color: #f4f4f4; padding: 15px; text-align: center; font-size: 11px; color: #999;'>
                © " + "{1}" + @" HR Management System. All rights reserved.
            </div>
        </div>";

        public const string PasswordResetBody = @"
        <div style='max-width: 500px; margin: 0 auto; font-family: Segoe UI, sans-serif; border: 1px solid #ddd; border-radius: 10px; overflow: hidden;'>
            <div style='background: #f4f4f4; padding: 20px; border-bottom: 3px solid " + CorporateColor + @";'>
                <h2 style='color: " + CorporateColor + @"; margin: 0;'>HR-PMS</h2>
            </div>
            <div style='padding: 20px;'>
                <h3 style='color: #333;'>Password Reset Request</h3>
                <p style='color: #555;'>We received a request to reset your password. Use the code below to proceed:</p>
                <div style='background: #f4f4f4; padding: 20px; text-align: center; font-size: 28px; font-weight: bold; color: " + CorporateColor + @"; letter-spacing: 5px;'>
                    {0}
                </div>
                <p style='color: #555;'>If you did not request this, please contact your System Admin immediately.</p>
                <p style='color: #999; font-size: 12px;'>Expires in 15 minutes.</p>
            </div>
        </div>";

        public const string EmailChangeBody = @"
        <div style='max-width: 500px; margin: 0 auto; font-family: Segoe UI, sans-serif; border: 1px solid #f0f0f0; border-radius: 12px; overflow: hidden;'>
            <div style='background-color: " + CorporateColor + @"; padding: 20px; text-align: center;'>
                <h1 style='color: white; margin: 0;'>HR-PMS</h1>
            </div>
            <div style='padding: 30px; text-align: center;'>
                <h2 style='color: #333;'>Email Change Verification</h2>
                <p style='color: #666;'>Use the code below to verify your <b>new email address</b>:</p>
                <div style='margin: 30px auto; padding: 15px; background-color: #f9f9f9; border: 2px dashed " + CorporateColor + @"; border-radius: 8px; display: inline-block;'>
                    <span style='font-size: 32px; font-weight: bold; letter-spacing: 8px; color: " + CorporateColor + @";'>{0}</span>
                </div>
                <p style='color: #e74c3c; font-size: 13px;'>If you did not initiate this change, please secure your account immediately.</p>
            </div>
        </div>";
    }
}
