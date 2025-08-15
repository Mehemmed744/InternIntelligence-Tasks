using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Application.DtoforUI
{
    public class TranslateDto
    {
        public string HistoryOfWords { get; set; }
        public DateTime LastUpdatedTime { get; set; }
        public string SavedTranslation { get; set; }
    }
}
