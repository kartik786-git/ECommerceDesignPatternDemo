using ECommerce.Core.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Core.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ECommerceDbContext _context;
        public IRepository<DbProduct> Products { get; private set; }
        public IRepository<DbOrder> Orders { get; private set; }

        public UnitOfWork(ECommerceDbContext context)
        {
            _context = context;
            Products = new Repository<DbProduct>(_context);
            Orders = new Repository<DbOrder>(_context);
        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
