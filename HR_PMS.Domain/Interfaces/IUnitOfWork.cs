using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        Task<int> CompleteAsync();
    }
}
