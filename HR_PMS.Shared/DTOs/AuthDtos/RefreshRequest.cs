using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public record RefreshRequest(
        string AccessToken,
        string RefreshToken
    );
}
