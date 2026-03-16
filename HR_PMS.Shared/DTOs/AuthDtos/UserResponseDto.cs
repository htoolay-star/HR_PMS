using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public record UserResponseDto(
        Guid PublicId,
        string Username,
        string Email,
        string? ProfilePictureUrl,
        byte Gender,
        DateOnly? DateOfBirth,
        byte AccountStatus,
        bool IsEmailVerified,
        bool IsOnline,
        DateTime? LastLoginAt,
        List<string> Roles
    );
}
