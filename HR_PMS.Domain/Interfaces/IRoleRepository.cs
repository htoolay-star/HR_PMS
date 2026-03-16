using HR_PMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Interfaces
{
    public interface IRoleRepository
    {
        Task<Role?> GetByNameAsync(string name);
        Task AddAsync(Role role);
        Task<bool> AnyAsync(string name);
    }
}
