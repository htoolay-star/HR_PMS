using HR_PMS.Domain.Data;
using HR_PMS.Domain.Entities;
using HR_PMS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Repositories
{
    public class RoleRepository(AppDbContext context) : IRoleRepository
    {
        public async Task<Role?> GetByNameAsync(string name)
            => await context.Roles.FirstOrDefaultAsync(r => r.Name == name);

        public async Task AddAsync(Role role) => await context.Roles.AddAsync(role);

        public async Task<bool> AnyAsync(string name)
            => await context.Roles.AnyAsync(r => r.Name == name);
    }
}
