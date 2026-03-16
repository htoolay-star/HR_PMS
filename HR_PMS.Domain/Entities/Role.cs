using System;
using System.Collections.Generic;

namespace HR_PMS.Domain.Entities;

public partial class Role
{
    public byte RoleId { get; set; }

    public string Name { get; set; } = null!;

    public string? NormalizedName { get; set; }

    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public bool IsActive { get; set; }

    public byte RoleLevel { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
