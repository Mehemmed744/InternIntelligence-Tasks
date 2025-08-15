using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallTranslateProjectApi.Domain.Entities
{
    public class TranslateRequest
    {
        public string Text { get; set; }
        public string Source { get; set; }
        public string Target { get; set; }
    }
}
