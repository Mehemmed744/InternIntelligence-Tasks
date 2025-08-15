using Azure;
using SmallTranslateProjectApi.Application.Repositories.TranslateRepository1;
using SmallTranslateProjectApi.Domain.Entities;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance.Concretes.TranslateRepository
{
    public class TranslateWriteRepository : IWriteTranslateRepository
    {
        private readonly SmallTranslateProjectContext _context;
        public TranslateWriteRepository(SmallTranslateProjectContext context)
        {
            _context = context;
            
        }
        public Task<bool> AddAsync(Translate data)
        {
            _context.AddAsync(data);
            _context.SaveChanges();
            return null;
        }

        public Task<bool> DeleteAsync(System.Linq.Expressions.Expression<Func<Translate, bool>> ds)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync()
        {
            throw new NotImplementedException();
        }
    }
}
