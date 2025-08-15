using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using SmallTranslateProjectApi.Application.Repositories;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance.Concretes
{
    public class ReadRepository<T> : IReadrepository<T> where T : class
    {
        private readonly SmallTranslateProjectContext _context;
        private readonly DbSet<T> _dbSet;
        public ReadRepository(SmallTranslateProjectContext context)
        {
               _context = context;
            _dbSet = context.Set<T>();
        }

        public IQueryable<T> GetAll() => _dbSet;
        
        public Task<List<T>>GetAllAsync()=>_dbSet.ToListAsync();


        public async Task<T?> GetByIdAsync(string id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public Task<T> GetSingleAsync(Expression<Func<T, bool>> method)
        {
            return (Task<T>)_context.Set<T>().Where(method);
        }

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> method)
        {
            return _context.Set<T>().Where(method);
        }
    }
}