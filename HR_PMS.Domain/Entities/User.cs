using System;
using System.Collections.Generic;

namespace HR_PMS.Domain.Entities;

public partial class User
{
    public int UserId { get; set; }

    public Guid PublicId { get; set; }

    public string Username { get; set; } = null!;

    public string? NormalizedUsername { get; set; }

    public string Email { get; set; } = null!;

    public string? NormalizedEmail { get; set; }

    public string PasswordHash { get; set; } = null!;

    public string? ProfilePictureUrl { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public byte Gender { get; set; }

    public byte AccountStatus { get; set; }

    public bool IsEmailVerified { get; set; }

    public int AccessFailedCount { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public bool IsOnline { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiryTime { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<UserRole> UserRoleAssignedByNavigations { get; set; } = new List<UserRole>();

    public virtual ICollection<UserRole> UserRoleUsers { get; set; } = new List<UserRole>();
}
