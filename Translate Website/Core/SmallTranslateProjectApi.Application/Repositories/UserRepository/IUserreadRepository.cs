using SmallTranslateProjectApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Application.Repositories.UserRepository
{
   public interface IUserReadRepository
    {
        public List<User> GetAll();
        public Task<User> GetByIdAsync(Guid id);

        
        
        public Task<User> GetSingleAsync(Expression<Func<User,bool>> method);


    }
}
