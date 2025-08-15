using Microsoft.EntityFrameworkCore;
using SmallTranslateProjectApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance.DbContext1
{
   public class SmallTranslateProjectContext:DbContext
    {
        public SmallTranslateProjectContext(DbContextOptions options) : base(options)
        {
           
        }

        

       public DbSet<User> users {  get; set; }
       public DbSet <Translate> translates { get; set; }
        
    }
}
