using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Data.Seeder
{
    public interface IDbSeeder
    {
        Task SeedAsync();
    }
}
