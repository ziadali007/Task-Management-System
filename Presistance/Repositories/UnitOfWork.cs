using Domain.Contracts;
using Domain.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaskManagementDbContext _context;
        private readonly ConcurrentDictionary<Type, object> _repositories;

        public UnitOfWork(TaskManagementDbContext context)
        {
            _context = context;
            _repositories = new ConcurrentDictionary<Type, object>();
        }
        public IGenericRepository<T,TKey> GetRepository<T,TKey>() where T : BaseEntity<TKey>
        {
            var repo = _repositories.GetOrAdd(
                    typeof(T),
                    _ => new GenericRepository<T, TKey>(_context)
                );

            return (IGenericRepository<T, TKey>)repo;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
