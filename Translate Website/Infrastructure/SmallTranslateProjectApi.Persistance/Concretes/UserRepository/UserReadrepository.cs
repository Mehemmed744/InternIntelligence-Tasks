using Azure;
using Microsoft.EntityFrameworkCore;
using SmallTranslateProjectApi.Application.Repositories;
using SmallTranslateProjectApi.Application.Repositories.UserRepository;
using SmallTranslateProjectApi.Domain.Entities;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance.Concretes.UserRepository
{
    public class UserReadrepository : IUserReadRepository
    {   private  SmallTranslateProjectContext _smallTranslateProjectContext;
        public UserReadrepository(SmallTranslateProjectContext smallTranslateProjectContext)
        {
            _smallTranslateProjectContext = smallTranslateProjectContext;
        }

        internal static void GetSingleAsync()
        {
            throw new NotImplementedException();
        }

        public List<User> GetAll()
        {
            var value = _smallTranslateProjectContext.users.ToList();
            return value;
        }

        

        public async Task<User> GetByIdAsync(Guid id)
        {
            
            User value = await _smallTranslateProjectContext.users.FirstOrDefaultAsync(x=>x.Id==id);
            
            return  value;
        }

        public async Task<User> GetSingleAsync(Expression<Func<User,bool>> method)
        {  
            
            
                User value =await _smallTranslateProjectContext.users.FirstOrDefaultAsync(method);

                return value;
            
         
        }

      
    }
}
