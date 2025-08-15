using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Internal;
using SmallTranslateProjectApi.Persistance.AppsettingsConfigure;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance
{
    public class DesignTimeContextFactory : IDesignTimeDbContextFactory<SmallTranslateProjectContext>
    {
        public SmallTranslateProjectContext CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<SmallTranslateProjectContext> dbContextOptions = new();
            dbContextOptions.UseSqlServer(JsonFileRead.ReadJson);
            return new(dbContextOptions.Options);
        }
    }
}
