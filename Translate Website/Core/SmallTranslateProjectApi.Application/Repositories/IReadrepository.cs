using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Application.Repositories
{
    public interface IReadrepository<T> where T : class
    {
        public Task<List<T>> GetAllAsync();
        public Task<T?> GetByIdAsync (string id);
        
        public IQueryable<T> GetAll();
        public IQueryable<T> GetWhere(Expression<Func<T,bool>>method);
        public Task<T> GetSingleAsync(Expression<Func<T, bool>> method);
        
      
        


    }
}
