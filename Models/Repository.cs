using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using TequilasRestaurant.Data;

namespace TequilasRestaurant.Models
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected ApplicationDbContext _context { get; set; }
        private DbSet<T> _dbSet { get; set; }
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            // Implementation for retrieving all entities  
            return await _dbSet.ToListAsync();
        }
        //get all...
        public async Task<IEnumerable<T>> GetAllByIdAsync<TKey>(TKey id, string propertyName, QueryOptions<T> options)
        {
            IQueryable<T> query = _dbSet;
            if (options.HasWhere)
            {
                query = query.Where(options.Where);
            }
            if (options.HasOrderBy)
            {
                query = query.OrderBy(options.OrderBy);
            }
            foreach (var include in options.getIncludes())
            {
                query = query.Include(include);
            }
            query = query.Where( e=> EF.Property<TKey>(e, propertyName).Equals(id));
            return await  query.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id, QueryOptions<T> options)
        {
            IQueryable<T> query = _dbSet;
            if (options.HasWhere)
            {
                query = query.Where(options.Where);
            }
            if (options.HasOrderBy)
            {
                query = query.OrderBy(options.OrderBy);
            }
            foreach (var include in options.getIncludes())
            {
                query = query.Include(include);
            }
            var key = _context.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties.FirstOrDefault();
            var primaryKey = key?.Name ?? "Id"; // Default to "Id" if no primary key found
            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, primaryKey) == id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
             _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            T entity = await _dbSet.FindAsync(id);
             _dbSet.Remove(entity);
             await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            // Implementation for checking if an entity exists by ID  
            return false;
        }
    }
}
