using Microsoft.EntityFrameworkCore;
using SmallTranslateProjectApi.Application.Repositories.TranslateRepository;
using SmallTranslateProjectApi.Domain.Entities;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance.Concretes.TranslateRepository
{
    public class TranslateReadRepository : ITranslatereadrepository
    {   private readonly SmallTranslateProjectContext _context;
        public TranslateReadRepository(SmallTranslateProjectContext context)
        {
            _context = context;
        }
        public List<Translate> GetAll()
        {
            var item = _context.translates.ToList();
            return  item;
        }

        public Task<Translate> GetByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<Translate> GetSingleAsync(Expression<Func<Translate>> method)
        {
            throw new NotImplementedException();
        }

        public List<Translate> GetWhere(Expression<Func<Translate>> method)
        {
            throw new NotImplementedException();
        }
    }
}
