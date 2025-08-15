using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Domain.Entities
{
    public class Translate
    {
        public Guid Id { get; set; }
        public string HistoryOfWords { get; set; }
        public DateTime LastUpdatedTime { get; set; }
        public string SavedTranslation { get; set; }
        public Guid UserId { get; set; }    

        public User User { get; set; }
        

        


    }
}
