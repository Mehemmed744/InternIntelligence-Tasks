using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using SmallTranslateProjectApi.Application.Repositories;
using SmallTranslateProjectApi.Application.Repositories.TranslateRepository;
using SmallTranslateProjectApi.Application.Repositories.TranslateRepository1;
using SmallTranslateProjectApi.Application.Repositories.UserRepository;
using SmallTranslateProjectApi.Domain.Entities;
using SmallTranslateProjectApi.Persistance.AppsettingsConfigure;
using SmallTranslateProjectApi.Persistance.Concretes;
using SmallTranslateProjectApi.Persistance.Concretes.TranslateRepository;
using SmallTranslateProjectApi.Persistance.Concretes.UserRepository;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Umbraco.Core.Persistence;

namespace SmallTranslateProjectApi.Persistance.ServiceRegistration
{
    public static class ServiceRegistration
    {
        public static void AddPersistanceService(this IServiceCollection services) 
        {
            services.AddDbContext<SmallTranslateProjectContext>(options => options.UseSqlServer(JsonFileRead.ReadJson));
            services.AddTransient<IUserReadRepository, UserReadrepository>();
            services.AddTransient<IWriteUserRepository,WriteUserrepository>();
            services.AddTransient<IWriteTranslateRepository, TranslateWriteRepository>();
            services.AddTransient<ITranslatereadrepository, TranslateReadRepository>();




        }
    }
}
