using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public record AuthResponse(
        string Token,
        string RefreshToken,
        string Username,
        string Email,
        string Role,
        DateTime Expiration,
        byte MaxRoleLevel
    );
}
