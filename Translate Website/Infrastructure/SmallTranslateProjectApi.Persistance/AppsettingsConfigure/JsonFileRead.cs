using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using SmallTranslateProjectApi.Persistance.DbContext1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Persistance.AppsettingsConfigure
{
    public static class JsonFileRead
    {
        public static string ReadJson
        {
            get
                {
                ConfigurationManager configurationManager = new();
                configurationManager.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../../Presentation/SmallTranslateProjectAPI.API"));
                configurationManager.AddJsonFile("appsettings.json");
                return configurationManager.GetConnectionString("SQLServer");
            }
        }
    
    }
}
