using SmallTranslateProjectApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Application.Repositories.TranslateRepository
{
    public interface ITranslatereadrepository
    {
        public List<Translate> GetAll();
        public Task<Translate> GetByIdAsync(string id);

        
        public List<Translate> GetWhere(Expression<Func<Translate>> method);
        public Task<Translate> GetSingleAsync(Expression<Func<Translate>> method);


    }
}
