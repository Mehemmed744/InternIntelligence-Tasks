using Microsoft.EntityFrameworkCore;
using SmallTranslateProjectApi.Application.Repositories;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance.Concretes
{
    public class WriteRepository<T> : IWriteRepository<T> where T : class
    {
        private readonly SmallTranslateProjectContext _context;
        private readonly DbSet<T> _dbset;
        public WriteRepository(SmallTranslateProjectContext context)
        {
            _context = context;
            _dbset =context.Set<T>();
            
        }
        public Task<bool> AddAsync(T db) 
        {
            _dbset.AddAsync(db);


            return null;
        }
      

        public Task<bool> DeleteAsync(Expression<Func<T,bool>> ids) 
        {
           var value = _dbset.Where(ids).ExecuteDeleteAsync();
            
            return null;
        }

        public Task<bool> DeleteAsync(string id)
        {
            var value = _dbset.Find(id);
            _dbset.Remove(value);

            return null;
        }

        public Task<bool> UpdateAsync()
        {
            return null ;
        }
    }

}
