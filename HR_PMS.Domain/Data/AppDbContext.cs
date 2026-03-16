using System;
using System.Collections.Generic;
using HR_PMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HR_PMS.Domain.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles", "Identity", tb => tb.HasTrigger("trg_ProtectSystemRoles"));

            entity.HasIndex(e => e.IsActive, "IX_Roles_IsActive").HasFilter("([IsActive]=(1))");

            entity.HasIndex(e => e.NormalizedName, "IX_Roles_NormalizedName");

            entity.HasIndex(e => e.Name, "UQ_Roles_Name").IsUnique();

            entity.Property(e => e.RoleId).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.NormalizedName)
                .HasMaxLength(50)
                .HasComputedColumnSql("(upper([Name]))", true);
            entity.Property(e => e.RoleLevel).HasDefaultValue((byte)1);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", "Identity", tb => tb.HasTrigger("trg_Users_Audit"));

            entity.HasIndex(e => e.AccountStatus, "IX_Users_AccountStatus");

            entity.HasIndex(e => e.CreatedAt, "IX_Users_CreatedAt_Descending").IsDescending();

            entity.HasIndex(e => e.IsDeleted, "IX_Users_IsDeleted").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.NormalizedEmail, "IX_Users_NormalizedEmail");

            entity.HasIndex(e => e.NormalizedUsername, "IX_Users_NormalizedUsername");

            entity.HasIndex(e => e.RefreshToken, "IX_Users_RefreshToken").HasFilter("([RefreshToken] IS NOT NULL)");

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.HasIndex(e => e.PublicId, "UQ_Users_PublicId").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.LastLoginAt).HasColumnType("datetime");
            entity.Property(e => e.LockoutEnd).HasColumnType("datetime");
            entity.Property(e => e.NormalizedEmail)
                .HasMaxLength(100)
                .HasComputedColumnSql("(upper([Email]))", true);
            entity.Property(e => e.NormalizedUsername)
                .HasMaxLength(50)
                .HasComputedColumnSql("(upper([Username]))", true);
            entity.Property(e => e.ProfilePictureUrl).HasMaxLength(2048);
            entity.Property(e => e.PublicId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.RefreshToken).HasMaxLength(500);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.ToTable("UserRoles", "Identity", tb => tb.HasTrigger("trg_ProtectLastAdmin"));

            entity.HasIndex(e => e.RoleId, "IX_UserRoles_RoleId");

            entity.Property(e => e.AssignedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AssignedByNavigation).WithMany(p => p.UserRoleAssignedByNavigations)
                .HasForeignKey(d => d.AssignedBy)
                .HasConstraintName("FK_UserRoles_AssignedBy");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_UserRoles_Roles");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoleUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserRoles_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
