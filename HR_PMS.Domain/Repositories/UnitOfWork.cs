using HR_PMS.Domain.Data;
using HR_PMS.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Repositories
{
    public class UnitOfWork(AppDbContext context, IConfiguration configuration) : IUnitOfWork
    {
        public IUserRepository Users => _users ??= new UserRepository(context, configuration);
        public IRoleRepository Roles => _roles ??= new RoleRepository(context);

        private IUserRepository? _users;
        private IRoleRepository? _roles;

        public async Task<int> CompleteAsync() => await context.SaveChangesAsync();

        public void Dispose()
        {
            context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
