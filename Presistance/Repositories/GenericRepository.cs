using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Repositories
{
    public class GenericRepository<T,TKey> : IGenericRepository<T,TKey> where T : BaseEntity<TKey>
    {
        private readonly TaskManagementDbContext _context;
        public GenericRepository(TaskManagementDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking();
            if(typeof(T) == typeof(Categories))
            {
                query = _context.categories.Include(c => c.tasks).AsNoTracking() as IQueryable<T>;
            }
            return await query!.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(object id)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking();
            if (typeof(T) == typeof(Categories))
            {
               var category = await _context.categories
              .Include(c => c.tasks)
              .AsNoTracking()
              .FirstOrDefaultAsync(c => c.Id == (int)id);
                return category as T;
            }

            return await _context.Set<T>().FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }
        public async Task<bool> ToggleCompletedAsync(string id)
        {
            var task = await _context.tasks.FindAsync(id);
            if (task == null) return false;

            if (task.Completed)
            {
                task.Completed = false;
            }
            else
            {
                task.Completed = true;
            }
            return true;
        }
    }
}
