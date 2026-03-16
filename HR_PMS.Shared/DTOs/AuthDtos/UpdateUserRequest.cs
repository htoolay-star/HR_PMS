using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public record UpdateUserRequest(
        string? Username,
        string? ProfilePictureUrl,
        DateOnly? DateOfBirth,
        byte? Gender
    );
}
