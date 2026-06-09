using ECommerce.Core.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Core.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<DbProduct> Products { get; }
        IRepository<DbOrder> Orders { get; }
        Task<int> CompleteAsync();
    }
}
