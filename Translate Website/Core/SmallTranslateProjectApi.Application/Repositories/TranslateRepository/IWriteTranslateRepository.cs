using SmallTranslateProjectApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Application.Repositories.TranslateRepository1
{
    public interface IWriteTranslateRepository
    {
        public Task<bool> AddAsync(Translate data);
        public Task<bool> DeleteAsync(Expression<Func<Translate, bool>> ds);
        public Task<bool> UpdateAsync();
        public Task<bool> DeleteAsync(string id);


    }
}
