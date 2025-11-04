using stDbSetup.GPCExcavate;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stDbSetup.GPCExcavate
{
    public class Schema
    {
        public int Level { get; set; }
        public ulong Code { get; set; }
        public string Title { get; set; }
        public string? Definition { get; set; }
        public string? DefinitionExcludes { get; set; }
        public bool Active { get; set; }
        public List<Schema>? Childs { get; set; }
    }
    public class GPCItems
    {
        public string LanguageCode { get; set; }
        public string DateUtc { get; set; }
        public List<Schema>? Schema { get; set; }
    }
}
