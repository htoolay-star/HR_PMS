using HR_PMS.Domain.Entities;
using HR_PMS.Domain.Interfaces;
using HR_PMS.Shared.Constants;
using HR_PMS.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Data.Seeder
{
    public class DbSeeder(IUnitOfWork uow, SeedSettings settings) : IDbSeeder
    {
        public async Task SeedAsync()
        {
            await SeedRolesAsync();

            await SeedAdminAsync();

            await uow.CompleteAsync();
        }

        private async Task SeedRolesAsync()
        {
            var rolesToSeed = new List<(string Name, byte Level, bool IsSystem)>
            {
                (AuthRoles.Employee, 1, true),
                (AuthRoles.Admin, 100, true)
            };

            foreach (var r in rolesToSeed)
            {
                if (!await uow.Roles.AnyAsync(r.Name))
                {
                    await uow.Roles.AddAsync(new Role
                    {
                        Name = r.Name,
                        RoleLevel = r.Level,
                        IsSystemRole = r.IsSystem,
                        IsActive = true
                    });
                }
            }
        }

        private async Task SeedAdminAsync()
        {
            if (await uow.Users.ExistsAsync(settings.AdminEmail)) return;

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(settings.AdminPassword);
            var adminRole = await uow.Roles.GetByNameAsync(AuthRoles.Admin);

            if (adminRole == null) return;

            var adminUser = new User
            {
                PublicId = Guid.NewGuid(),
                Username = settings.AdminUserName,
                Email = settings.AdminEmail,
                PasswordHash = passwordHash,
                AccountStatus = 1,
                IsEmailVerified = true,
                IsOnline = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            };

            adminUser.UserRoleUsers.Add(new UserRole
            {
                RoleId = adminRole.RoleId,
                AssignedAt = DateTime.UtcNow,
                IsActive = true,
                AssignedBy = null
            });

            await uow.Users.AddAsync(adminUser);
        }
    }
}
