using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public record VerifyOtpRequest
    (
        Guid PublicId,
        string Otp
    );
}
