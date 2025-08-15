using SmallTranslateProjectApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Application.Repositories.UserRepository
{
 public interface IWriteUserRepository
    {
        public Task<bool> AddAsync(User data);
        public bool Delete(Expression<Func<User,bool>> ds);
        public Task<bool> UpdateAsync(Expression<Func<User,bool>>value,Expression<Func<User,bool>>update);
        public bool DeleteAsync(string id);
       
    }
}
