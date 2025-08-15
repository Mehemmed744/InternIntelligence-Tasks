using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Application.Repositories
{
    public interface IWriteRepository<T> where T : class
    {
       public Task<bool> AddAsync(T data);
        public Task<bool> DeleteAsync(Expression<Func<T,bool>> ds);
        public Task<bool> UpdateAsync();
       public Task<bool> DeleteAsync(string id);
    }
}
