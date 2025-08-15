using Azure;
using SmallTranslateProjectApi.Application.Repositories.TranslateRepository1;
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
    public class WriteUserrepository : IWriteUserRepository
    {
        private readonly SmallTranslateProjectContext _context;
        public WriteUserrepository(SmallTranslateProjectContext context)
        {
            _context = context;
        }
        public Task<bool> AddAsync(User data)
        {
            
            _context.AddAsync(data);
            _context.SaveChanges();
            return Task.FromResult(true);
        }

        public bool Delete(Expression<Func<User,bool>> ds)
        {
            var value = _context.users.FirstOrDefault(ds);
            _context.Remove(value);
            _context.SaveChanges();
            return true;
                
        }

        public bool DeleteAsync(string id)
        {
            _context.Remove(id);
            _context.SaveChanges();
            return true;
        }

        public Task<bool> UpdateAsync(Expression<Func<User,bool>> data,Expression<Func<User,bool>>update)
        {
            var value =_context.users.FirstOrDefault(data);
            _context.Remove(value);
            _context.AddAsync(update);
            _context.SaveChanges ();
            return Task.FromResult(true);
        }
    }
}
